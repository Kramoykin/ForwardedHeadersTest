# ForwardedHeadersTest

Минимальный ASP.NET Core проект для проверки чтения IP и forwarded headers без основного проекта.

Приложение слушает порт `5055`.

## Локальный запуск без Docker

```powershell
dotnet run --urls http://0.0.0.0:5055
```

## Запуск в Docker на Linux с host network

Скопировать директорию проекта на сервер и выполнить из нее:

```bash
docker compose -f docker-compose.host.yml up -d --build
```

Проверить контейнер:

```bash
docker ps --filter name=forwarded-headers-test
docker logs -f forwarded-headers-test
```

Остановить:

```bash
docker compose -f docker-compose.host.yml down
```

Важно: при `network_mode: host` секция `ports` не используется. Контейнер слушает порт напрямую на сетевом стеке хоста.

## Проверка с самого сервера

Без forwarded header:

```bash
curl http://localhost:5055/
```

С forwarded header:

```bash
curl \
  -H "X-Forwarded-For: 203.0.113.10" \
  -H "X-Forwarded-Proto: https" \
  -H "X-Forwarded-Host: test.example.com" \
  http://localhost:5055/
```

Endpoint, похожий на регистрацию:

```bash
curl -X POST \
  -H "X-Forwarded-For: 203.0.113.10" \
  -H "User-Agent: TestClient/1.0" \
  http://localhost:5055/registration/student
```

Ожидаемо:

- `RemoteIpAddress` станет `203.0.113.10`, потому что включен `UseForwardedHeaders()`.
- `SelectedIp` тоже станет `203.0.113.10`, потому что endpoint вручную читает первый IP из `X-Forwarded-For`.

## Проверка реального IP без Nginx

С внешней машины открой:

```bash
curl http://SERVER_PUBLIC_IP:5055/
```

Если контейнер запущен с `network_mode: host`, в ответе `RemoteIpAddress` должен быть внешний IP клиента, а не docker gateway вида `172.x.x.x`.

Если порт закрыт, временно открыть его в firewall/security group или проверить локально с сервера.

## Замечание по безопасности

В `Program.cs` для диагностики используется:

```csharp
options.KnownNetworks.Clear();
options.KnownProxies.Clear();
```

Это сделано, чтобы тестовое приложение принимало `X-Forwarded-*` от любого источника. В production так делать не стоит: нужно явно указывать доверенные proxy.
