#!/bin/sh
# Run it on the VPS, the first time and for every update
set -eu

# A function, so that pulling a new version of this file doesn't change it halfway
main() {
    cd "$(dirname "$0")"

    git pull --ff-only
    git -C ../AlloyClient pull --ff-only # the server uses its XMLs

    docker compose build --pull # the old version keeps running meanwhile

    running=$(docker compose ps -q)
    if [ -n "$running" ]; then # there's nothing the first time
        echo "Stopping the servers, this saves the players..."
        docker compose stop gameserver accountserver
    fi

    docker compose run --rm --no-deps accountserver sh -c '
        cd data
        for file in alloy.db alloy-log.db; do
            rm -f "$file.bak"
            if [ -f "$file" ]; then cp "$file" "$file.bak"; fi
        done'

    if ! docker compose up -d --remove-orphans --wait; then
        docker compose logs --tail 40
        echo "Something didn't start, that's the end of the logs." >&2
        exit 1
    fi

    docker image prune -f --filter label=project=alloy-server > /dev/null # the old versions
    echo "The server is running."
}

main
exit
