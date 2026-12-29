using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Common.Database.Models;
using Common.Resources.Config;
using Common.Resources.Xml;
using Common.Utilities;
using LiteDB;

namespace Common.Database;

public static class DbClient {
    private const int MaxAccountsPerIp = 3000;
    private const int MaxLegends = 20;
    
    public static ILiteCollection<Account> Accounts;
    public static ILiteCollection<Login> Logins;
    public static ILiteCollection<Guild> Guilds;
    public static ILiteCollection<MuteRecord> Mutes;
    public static ILiteCollection<BanRecord> Bans;
    public static ILiteCollection<DeathRecord> DeathRecords;
    
    public static LiteDatabase DbCon;

    // The last save of each account. Returns when it finished
    private static readonly ConcurrentDictionary<int, Task<long>> _lastSaves = new();
    private static readonly ConcurrentDictionary<int, Task> _lastDeathSaves = new();
    
    public static void Load(string dbFilePath) {
        var connectionString = new ConnectionString() {
            Filename = dbFilePath,
            Connection = ConnectionType.Shared
        };
        
        DbCon = new LiteDatabase(connectionString);
        Accounts = DbCon.GetCollection<Account>();
        Logins = DbCon.GetCollection<Login>();
        Guilds = DbCon.GetCollection<Guild>();
        Mutes = DbCon.GetCollection<MuteRecord>();
        Bans = DbCon.GetCollection<BanRecord>();
        DeathRecords = DbCon.GetCollection<DeathRecord>();

        DbWriter<Account>.Init();
        DbWriter<Login>.Init();
        DbWriter<Guild>.Init();
        DbWriter<MuteRecord>.Init();
        DbWriter<BanRecord>.Init();
        DbWriter<DeathRecord>.Init();
        
        Accounts.EnsureIndex(x => x.Name, true);
        Accounts.EnsureIndex(x => x.GuildId);
        Logins.EnsureIndex(x => x.Name, true);
        Guilds.EnsureIndex(x => x.Name, true);
        Mutes.EnsureIndex(x => x.TargetAccId);
        Mutes.EnsureIndex(x => x.ModeratorAccId);
        Mutes.EnsureIndex(x => x.Reason);
        Bans.EnsureIndex(x => x.TargetAccId);
        Bans.EnsureIndex(x => x.ModeratorAccId);
        Bans.EnsureIndex(x => x.Reason);
        Bans.EnsureIndex(x => x.IpAddress);
        DeathRecords.EnsureIndex(x => x.AccId);
        DeathRecords.EnsureIndex(x => x.DeathTime);
        DeathRecords.EnsureIndex(x => x.TotalFame);
    }

    public static async Task FlushAsync<T>(T model) where T : class {
        await DbWriter<T>.WriteAsync(model);
    }
    
    // Accounts are changed by the game thread while the writer thread saves them, so a copy is what gets written.
    // Locks only make sense while the server is running, saving them would make the account unusable after a crash
    public static async Task SaveAccountAsync(Account acc) {
        _ = WriteAccountAsync(acc);
    }

    // For the AccountServer, clients request the account again as soon as they get a response
    private static async Task<bool> SaveAccountAndWaitAsync(Account acc) {
        return await WriteAccountAsync(acc);
    }

    private static Task<bool> WriteAccountAsync(Account acc) {
        var written = DbWriter<Account>.WriteAndWaitAsync(CopyToSave(acc));
        _lastSaves[acc.Id] = GetFinishTime(written);
        return written;
    }

    private static async Task<long> GetFinishTime(Task written) {
        await written;
        return Stopwatch.GetTimestamp();
    }

    // Whether an account that started being read at the given timestamp could be missing changes made by this process
    public static bool SavedSince(int accId, long timestamp) {
        return _lastSaves.TryGetValue(accId, out var save) && (!save.IsCompletedSuccessfully || save.Result >= timestamp);
    }

    public static async Task WaitForSaveAsync(int accId) {
        if (_lastSaves.TryGetValue(accId, out var save))
            await save;
        if (_lastDeathSaves.TryGetValue(accId, out var deathSave))
            await deathSave;
    }

    private static Account CopyToSave(Account acc) {
        var copy = DbCon.Mapper.ToObject<Account>(DbCon.Mapper.ToDocument(acc));
        copy.LockOwner = Guid.Empty;
        return copy;
    }

    public static Character CopyCharacter(Character chr) {
        return DbCon.Mapper.ToObject<Character>(DbCon.Mapper.ToDocument(chr));
    }

    // To be called by the GameServer before it accepts any player
    public static void ReleaseAccountLocks() {
        foreach (var acc in Accounts.Find(i => i.LockOwner != Guid.Empty).ToArray()) {
            acc.LockOwner = Guid.Empty;
            Accounts.Update(acc);
        }
    }

    public static async Task Dispose() {
        await DbWriter<Account>.StopAsync();
        await DbWriter<Login>.StopAsync();
        await DbWriter<Guild>.StopAsync();
        await DbWriter<MuteRecord>.StopAsync();
        await DbWriter<BanRecord>.StopAsync();
        await DbWriter<DeathRecord>.StopAsync();
        DbCon.Dispose();
    }
    
    public static bool IsValidUsername(string name) {
        return !string.IsNullOrWhiteSpace(name) && name.Length > 0 && name.Length < 11 && name.All(char.IsLetter);
    }

    public static bool IsValidPassword(string password) {
        return !string.IsNullOrWhiteSpace(password) && password.Length > 8;
    }
    
    public static async Task<RegisterStatus> RegisterAsync(string username, string password, string ip) {
        if (!IsValidUsername(username))
            return RegisterStatus.InvalidName;
        if (!IsValidPassword(password))
            return RegisterStatus.InvalidPassword;

        var status = RegisterStatus.Success;

        var lowerName = username.ToLower();

        // Check name in use
        if (Logins.Exists(i => i.Name.Equals(lowerName)))
            status = RegisterStatus.NameInUse;

        // Check accounts per ip
        else if (Logins.Count(i => i.IpAddress == ip) >= MaxAccountsPerIp)
            status = RegisterStatus.MaxAccountsReached;

        if (status == RegisterStatus.Success) {
            // Used for password encryption
            var salt = MathUtils.GenerateSalt();

            var acc = new Account {
                Name = username,
                MaxChars = NewAccountsConfig.Config.MaxChars,
                VaultCount = NewAccountsConfig.Config.VaultCount,
                Stats = new AccountStats {
                    CurrentCredits = NewAccountsConfig.Config.Credits,
                    TotalCredits = NewAccountsConfig.Config.Credits,
                    CurrentFame = NewAccountsConfig.Config.Fame,
                    TotalFame = NewAccountsConfig.Config.Fame,
                    ClassStats = NewAccountsConfig.CreateClassStats()
                }
            };
            var login = new Login {
                Name = lowerName, IpAddress = ip, PasswordHash = (password + salt).ToSHA1(),
                PasswordSalt = salt
            };

            if (!await DbWriter<Account>.WriteAndWaitAsync(acc) || !await DbWriter<Login>.WriteAndWaitAsync(login))
                status = RegisterStatus.InternalError;
        }

        return status;
    }
    
    public static (Account Acc, VerifyStatus Status) VerifyAccount(string username, string password, Guid gameServerGuid) {
        var status = VerifyStatus.Success;

        var login = Logins.FindOne(l => l.Name == username);
        if (login == null) {
            status = VerifyStatus.InvalidCredentials;
            return (null, status);
        }

        var hash = (password + login.PasswordSalt).ToSHA1();
        if (login.PasswordHash != hash) {
            status = VerifyStatus.InvalidCredentials;
            return (null, status);
        }

        var acc = Accounts.FindOne(acc => acc.Name == login.Name);
        if (acc == null) {
            status = VerifyStatus.InternalError;
            return (null, status);
        }

        if (acc.LockOwner != gameServerGuid) {
            if (acc.LockOwner != Guid.Empty) {
                status = VerifyStatus.AccountInUse;
                return (null, status);
            }
            
            // Lock account to the specified GameServer instance
            acc.LockOwner = gameServerGuid;
        }

        return (acc, status);
    }
    
    public static async Task<(Character Char, CreateCharacterStatus Status)> CreateCharacterAsync(Account acc, ushort objectType, ushort skinType) {
        Character chr = null;
        var status = CreateCharacterStatus.Success;

        if (acc == null) {
            status = CreateCharacterStatus.InternalError;
        }
        else if (acc.Characters.Count(c => !c.IsDead && !c.IsDeleted) >= acc.MaxChars) {
            status = CreateCharacterStatus.MaxCharactersReached;
        }
        else if (skinType != 0 && !acc.OwnedSkins.Contains(skinType)) {
            status = CreateCharacterStatus.SkinNotOwned;
        }
        else // Success, create character here
        {
            var charId = acc.NextCharId;
            var classDesc = XmlLibrary.PlayerDescs[objectType];
            chr = new Character {
                CharId = charId,
                XpPoints = NewCharsConfig.Config.Experience,
                Level = NewCharsConfig.Config.Level,
                ObjectType = objectType,
                ItemTypes = Enumerable.Repeat(-1, 20).ToArray(),
                ItemDatas = Enumerable.Repeat((byte)0, 20).ToArray(),
                TextureOne = NewCharsConfig.Config.Tex1,
                TextureTwo = NewCharsConfig.Config.Tex2,
                SkinType = skinType,
                HealthPotions = NewCharsConfig.Config.HealthPotions,
                MagicPotions = NewCharsConfig.Config.MagicPotions,
                HasBackpack = NewCharsConfig.Config.HasBackpack,
                CreatedAt = DateTime.UtcNow,
                Stats = new CharacterStats {
                    Hp = classDesc.Stats[StatType.MaxHP].StartValue,
                    MaxHp = classDesc.Stats[StatType.MaxHP].StartValue,
                    Mp = classDesc.Stats[StatType.MaxMP].StartValue,
                    MaxMp = classDesc.Stats[StatType.MaxMP].StartValue,
                    Attack = classDesc.Stats[StatType.Attack].StartValue,
                    Defense = classDesc.Stats[StatType.Defense].StartValue,
                    Speed = classDesc.Stats[StatType.Speed].StartValue,
                    Dexterity = classDesc.Stats[StatType.Dexterity].StartValue,
                    Vitality = classDesc.Stats[StatType.Vitality].StartValue,
                    Wisdom = classDesc.Stats[StatType.Wisdom].StartValue
                },
                CombatStats = new CombatStats(),
                ExplorationStats = new ExplorationStats(),
                KillStats = new KillStats(),
                DungeonStats = new DungeonStats()
            };
            
            for (var i = 0; i < classDesc.Equipment.Length; i++) {
                var itemType = classDesc.Equipment[i];
                chr.ItemTypes[i] = itemType;
            }

            acc.NextCharId++;
            acc.Characters.Add(chr);
            await SaveAccountAsync(acc);
        }

        return (chr, status);
    }
    
    public static async Task<DeleteCharStatus> DeleteCharacterAsync(Account acc, int charId) {
        var chr = acc.Characters.FirstOrDefault(c => c.CharId == charId);
        if (chr == null)
            return DeleteCharStatus.NotFound;

        // Perform a "soft" delete, doesn't actually delete from database, instead we mark it as deleted
        chr.IsDeleted = true;
        return await SaveAccountAndWaitAsync(acc) // Characters are stored inside of their account
            ? DeleteCharStatus.Success
            : DeleteCharStatus.InternalError;
    }

    public static Account GetAccount(string name) {
        return Accounts.FindOne(i => i.Name == name);
    }

    // Clients request it as soon as they die, WaitForSaveAsync also waits for this
    public static void SaveDeathRecord(DeathRecord death) {
        _lastDeathSaves[death.AccId] = DbWriter<DeathRecord>.WriteAndWaitAsync(death);
    }

    public static DeathRecord GetDeathRecord(int accId, int charId) {
        return DeathRecords.FindOne(i => i.AccId == accId && i.CharId == charId);
    }

    // Most recent first
    public static DeathRecord[] GetDeathsForAccount(int accId, int limit) {
        return DeathRecords.Query()
            .Where(i => i.AccId == accId)
            .OrderByDescending(i => i.DeathTime)
            .Limit(limit)
            .ToArray();
    }

    // The deaths with the most fame. Null if the timespan isn't valid
    public static DeathRecord[] GetLegends(string timespan) {
        var deaths = DeathRecords.Query();
        switch (timespan) {
            case "week":
                var lastWeek = DateTime.UtcNow.AddDays(-7);
                deaths = deaths.Where(i => i.DeathTime >= lastWeek);
                break;
            case "month":
                var lastMonth = DateTime.UtcNow.AddDays(-30);
                deaths = deaths.Where(i => i.DeathTime >= lastMonth);
                break;
            case "all":
                break;
            default:
                return null;
        }

        return deaths.OrderByDescending(i => i.TotalFame).Limit(MaxLegends).ToArray();
    }

    // For these, use the instance that belongs to the player if they're online. Changes would be overwritten otherwise
    public static async Task BanAccountAsync(Account acc, int moderatorAccId, string reason, TimeSpan? duration, string ip = null) {
        acc.IsBanned = true;
        await SaveAccountAsync(acc);
        await FlushAsync(new BanRecord {
            TargetAccId = acc.Id,
            ModeratorAccId = moderatorAccId,
            Reason = reason,
            IpAddress = ip,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow + (duration ?? TimeSpan.Zero),
            Permanent = duration == null
        });
    }

    public static async Task UnbanAccountAsync(Account acc) {
        acc.IsBanned = false;
        await SaveAccountAsync(acc);
        Bans.DeleteMany(i => i.TargetAccId == acc.Id);
    }

    public static bool HasActiveBan(int accId) {
        // Dates are read in local time
        return Bans.Find(i => i.TargetAccId == accId).ToArray().Any(IsActive);
    }

    public static bool IsIpBanned(string ip) {
        return ip != null && Bans.Find(i => i.IpAddress == ip).ToArray().Any(IsActive);
    }

    private static bool IsActive(BanRecord ban) {
        return ban.Permanent || ban.ExpiresAt.ToUniversalTime() > DateTime.UtcNow;
    }

    // The one that the account was registered from
    public static string GetRegisteredIp(Account acc) {
        var lowerName = acc.Name.ToLower();
        return Logins.FindOne(i => i.Name == lowerName)?.IpAddress;
    }

    public static RenameStatus RenameAccount(Account acc, string newName) {
        var status = ChangeName(acc, newName);
        if (status == RenameStatus.Success)
            _ = SaveAccountAsync(acc);
        return status;
    }

    public static async Task<RenameStatus> BuyNameAsync(Account acc, string newName) {
        var cost = NewAccountsConfig.Config.NameCost;
        if (acc.Stats.CurrentCredits < cost)
            return RenameStatus.NotEnoughCredits;
        if (acc.Name == newName)
            return RenameStatus.SameName;

        var status = ChangeName(acc, newName);
        if (status != RenameStatus.Success)
            return status;

        acc.Stats.CurrentCredits -= cost;
        return await SaveAccountAndWaitAsync(acc) ? RenameStatus.Success : RenameStatus.InternalError;
    }

    // It's also the name used to log in. The account still has to be saved
    private static RenameStatus ChangeName(Account acc, string newName) {
        if (!IsValidUsername(newName))
            return RenameStatus.InvalidName;

        var lowerName = acc.Name.ToLower();
        var newLowerName = newName.ToLower();
        var login = Logins.FindOne(i => i.Name == lowerName);
        if (login == null)
            return RenameStatus.InternalError;
        if (newLowerName != lowerName && Logins.Exists(i => i.Name == newLowerName))
            return RenameStatus.NameInUse;

        login.Name = newLowerName;
        acc.Name = newName;
        Logins.Update(login); // Right away, so nobody else can take it
        return RenameStatus.Success;
    }

    public static async Task MuteAccountAsync(Account acc, int moderatorAccId, string reason, TimeSpan? duration = null) {
        acc.IsMuted = true;
        acc.MutedUntil = duration == null ? null : DateTime.UtcNow + duration;
        await SaveAccountAsync(acc);
        await FlushAsync(new MuteRecord {
            TargetAccId = acc.Id,
            ModeratorAccId = moderatorAccId,
            Reason = reason,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = acc.MutedUntil ?? DateTime.MaxValue
        });
    }

    public static async Task UnmuteAccountAsync(Account acc) {
        acc.IsMuted = false;
        acc.MutedUntil = null;
        await SaveAccountAsync(acc);
        Mutes.DeleteMany(i => i.TargetAccId == acc.Id);
    }

    public static async Task<BuyStatus> BuyCharSlotAsync(Account acc) {
        var cost = NewAccountsConfig.Config.CharSlotCost;
        if (acc.Stats.CurrentFame < cost)
            return BuyStatus.NotEnoughFame;

        acc.Stats.CurrentFame -= cost;
        acc.MaxChars++;

        return await SaveAccountAndWaitAsync(acc) ? BuyStatus.Success : BuyStatus.InternalError;
    }

    public static async Task<BuyStatus> BuySkinAsync(Account acc, ushort skinType) {
        if (!XmlLibrary.SkinDescs.ContainsKey(skinType))
            return BuyStatus.InvalidSkin;
        if (acc.OwnedSkins.Contains(skinType))
            return BuyStatus.AlreadyOwned;

        var cost = NewAccountsConfig.Config.SkinCost;
        if (acc.Stats.CurrentCredits < cost)
            return BuyStatus.NotEnoughCredits;

        acc.Stats.CurrentCredits -= cost;
        acc.OwnedSkins.Add(skinType);

        return await SaveAccountAndWaitAsync(acc) ? BuyStatus.Success : BuyStatus.InternalError;
    }

    public static async Task<bool> ChangePasswordAsync(Account acc, string newPassword) {
        var lowerName = acc.Name.ToLower();
        var login = Logins.FindOne(l => l.Name == lowerName);
        if (login == null)
            return false;

        login.PasswordSalt = MathUtils.GenerateSalt();
        login.PasswordHash = (newPassword + login.PasswordSalt).ToSHA1();
        return await DbWriter<Login>.WriteAndWaitAsync(login);
    }
}
