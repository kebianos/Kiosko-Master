#!/bin/sh
printf '\033c\033]0;%s\a' Kiosko-Master
base_path="$(dirname "$(realpath "$0")")"
"$base_path/Kiosko-Master.x86_64" "$@"
