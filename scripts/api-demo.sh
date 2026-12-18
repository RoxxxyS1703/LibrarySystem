#!/usr/bin/env bash
# Проверка REST API /user: CRUD-запросы в формате JSON и обработка ошибок.
# Запуск: сначала `dotnet run --project src/Library.Api`, затем `bash scripts/api-demo.sh`
H=${1:-http://localhost:5080}
req() {
  local method=$1 url=$2 body=$3
  echo -e "\e[1;34m>>> $method $url\e[0m ${body:+$body}"
  if [ -n "$body" ]; then
    curl -s -w "\n<<< HTTP %{http_code}\n\n" -X "$method" "$H$url" -H 'Content-Type: application/json' -d "$body"
  else
    curl -s -w "\n<<< HTTP %{http_code}\n\n" -X "$method" "$H$url"
  fi
}
echo -e "\e[1;34m>>> POST /user\e[0m {\"Login\":\"example_user\",\"PassHash\":\"hashed_password\"}"
RESP=$(curl -s -w "\n<<< HTTP %{http_code}" -X POST "$H/user" -H 'Content-Type: application/json' \
  -d '{"Login":"example_user","PassHash":"hashed_password"}')
echo -e "$RESP\n"
ID=$(echo "$RESP" | head -1 | sed -E 's/.*"id":([0-9]+).*/\1/')
req GET    /user/$ID
req PUT    /user/$ID    '{"Login":"example_user2","PassHash":"new_hashed_password"}'
req GET    /user
req DELETE /user/$ID
req GET    /user/$ID
req POST   /user        '{"Login":"","PassHash":"x"}'
req POST   /user        '{"Login":"petrov","PassHash":"x"}'
