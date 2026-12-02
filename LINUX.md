---
type: doc
status: active
tags: [rezi, linux, setup, aspire, docker, dotnet]
relatedTo: [rezi-project]
---

# Running Rezi on Linux

## What runs on Linux, and what does not

| Part | Linux | Why |
|---|---|---|
| `Rezi.Api` (the whole backend) | ✅ | ASP.NET Core is cross-platform. |
| PostgreSQL | ✅ | Runs in Docker, started by Aspire. |
| `Rezi.AppHost` + Aspire dashboard | ✅ | Aspire runs on Linux; needs Docker. |
| `Rezi.Tests` (26 tests) | ✅ | Integration tests start PostgreSQL with Testcontainers (Docker). |
| Scalar API page (`/scalar`) | ✅ | In any browser. **This is the client on Linux.** |
| `Rezi` (the MAUI app) | ❌ | .NET MAUI has no Linux target; this project targets Windows only. |

So on Linux you run the full server and use it through **Scalar** in the browser (or `curl`).
Every feature of the app is an API endpoint, so everything can be tried there.

> These steps use the standard .NET 10, Docker and Aspire tooling. The commands are the same ones
> used on Windows; the Linux-specific parts (installing, Docker permissions, certificates) follow
> the official tools' documented behaviour.

## 1. Install the tools

You need **git**, **curl**, the **.NET 10 SDK** and **Docker**.

### .NET 10 SDK

Ubuntu 24.04+ / Debian (package from the distribution):
```bash
sudo apt update
sudo apt install -y dotnet-sdk-10.0
```

Fedora:
```bash
sudo dnf install -y dotnet-sdk-10.0
```

Any distribution (no root needed, installs into `~/.dotnet`):
```bash
curl -sSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
bash dotnet-install.sh --channel 10.0
echo 'export DOTNET_ROOT=$HOME/.dotnet' >> ~/.bashrc
echo 'export PATH=$PATH:$DOTNET_ROOT:$DOTNET_ROOT/tools' >> ~/.bashrc
source ~/.bashrc
```

Check: `dotnet --list-sdks` must show a `10.0.x` line.

### Docker

Ubuntu / Debian:
```bash
sudo apt install -y docker.io
sudo usermod -aG docker $USER      # lets you use docker without sudo
```
Fedora: `sudo dnf install -y moby-engine && sudo systemctl enable --now docker`, then the same
`usermod` line. Docker Desktop for Linux also works.

**Log out and log in again** (the group change needs a new session), then check:
```bash
docker run --rm hello-world
```
Aspire and Testcontainers both talk to `/var/run/docker.sock`; this must work without `sudo`.

## 2. Get the code

```bash
git clone https://github.com/Norbert125/Rezi_rpoject.git
cd Rezi_rpoject
dotnet tool restore        # installs dotnet-ef (only needed to create new migrations)
```

**Do not build the whole solution** (`dotnet build` in the root or `dotnet build Rezi.slnx`): it
contains the Windows-only MAUI project and fails with `NETSDK1100`. Build or run the server
projects directly, as below. They do not reference the MAUI project.

## 3. HTTPS development certificate

The API and the Aspire dashboard use HTTPS locally.
```bash
dotnet dev-certs https --trust
```
On Ubuntu and Fedora this trusts the certificate for .NET and the system. Some browsers keep their
own certificate store and may still warn once; accept it for `localhost`. If trusting fails on your
distribution, use the HTTP option in step 5.

## 4. Admin account (user-secrets)

```bash
dotnet user-secrets set "Admin:Email" "admin@rezi.local" --project Rezi.Api
dotnet user-secrets set "Admin:Password" "<choose a password>" --project Rezi.Api
```
The password needs an uppercase letter, a lowercase letter, a digit and a symbol. On Linux the
secrets are stored in `~/.microsoft/usersecrets/`, outside the repository. The API creates this
admin account the first time it starts.

## 5. Start everything

```bash
dotnet run --project Rezi.AppHost
```
- The first start downloads the PostgreSQL image and builds the API (a minute or two).
- The console prints the **Aspire dashboard** address with a login token, like
  `https://localhost:17034/login?t=...`. Open it to see the database, the API, logs and traces.
- When the `api` resource is *Running*, the API is at **https://localhost:7279** and the
  interactive API page at **https://localhost:7279/scalar**.
- The database tables and the county list are created automatically (migrations run at startup).

**HTTP instead of HTTPS** (if the certificate is a problem):
```bash
ASPIRE_ALLOW_UNSECURED_TRANSPORT=true dotnet run --project Rezi.AppHost --launch-profile http
```
Then the API is at **http://localhost:5079** (Scalar: `http://localhost:5079/scalar`).

Stop with **Ctrl+C**. The data stays in a Docker volume for the next start.

## 6. Import the data

The exam files are **not in the repository** (the originals contain candidates' names). Copy the
CSV files into a `data/` folder in the repo (it is git-ignored):

| File | Content |
|---|---|
| `data/2023.csv` … `data/2026.csv` | rankings (`Pozitie,Nr_Concurs,Judet,Nume_Prenume,Scor_Simplu,Scor_Ponderat,source_file`) |
| `data/locuri-2024.csv` … `data/locuri-2026.csv` | places per specialty (`Specialitate,Total`) |

Log in as admin and upload them with `curl` (a cookie file keeps the login; `-k` accepts the
local certificate):
```bash
API=https://localhost:7279/api/v1
read -s -p "Admin password: " PW; echo

curl -sk -c cookies.txt -H 'Content-Type: application/json' \
  -d "{\"email\":\"admin@rezi.local\",\"password\":\"$PW\"}" \
  "$API/auth/login?useCookies=true" -o /dev/null -w "login: %{http_code}\n"

for y in 2023 2024 2025 2026; do
  curl -sk -b cookies.txt -F year=$y -F file=@data/$y.csv "$API/imports/rankings"; echo
done
for y in 2024 2025 2026; do
  curl -sk -b cookies.txt -F year=$y -F file=@data/locuri-$y.csv "$API/imports/places"; echo
done
rm cookies.txt; unset PW
```
Each import answers like `{"year":2025,"rows":6956}`.

You can do the same in Scalar: run `POST /api/v1/auth/login` with `useCookies=true` (the browser
keeps the cookie), then `POST /api/v1/imports/rankings` with a year and a file.

## 7. Try it

In Scalar (`/scalar`) or with curl:

| What | Request |
|---|---|
| Where would 760 have placed me? | `GET /api/v1/standing?score=760` |
| A year's ranking, page by page | `GET /api/v1/results?year=2026&limit=50`, then `&afterRank=<nextAfterRank>` |
| Places per specialty | `GET /api/v1/specialties` |
| Years and counties | `GET /api/v1/meta` |
| Register / log in | `POST /api/v1/auth/register`, `POST /api/v1/auth/login?useCookies=true` |
| Save a score (logged in) | `POST /api/v1/scores` with `{"label":"Mock exam","score":760}` |
| My saved scores | `GET /api/v1/scores` |

```bash
curl -sk "https://localhost:7279/api/v1/standing?score=760"
```

## 8. Run the tests

Docker must be running (the integration tests start their own throwaway PostgreSQL):
```bash
dotnet test Rezi.Tests
```
Expected: `Passed! - Failed: 0, Passed: 26`.

## 9. Reset the database

Stop the AppHost, then remove the PostgreSQL volume (this deletes all imported data and accounts):
```bash
docker volume ls | grep -i postgres
docker volume rm <that volume name>
```
The next start creates an empty database again (import the data again afterwards).

## 10. Troubleshooting

| Problem | Fix |
|---|---|
| `NETSDK1100 ... targeting Windows` | You built the whole solution. Use `dotnet run --project Rezi.AppHost` / `dotnet test Rezi.Tests`. |
| `permission denied ... /var/run/docker.sock` | Add yourself to the `docker` group (step 1) and log in again. |
| Tests fail with "Docker is either not running or misconfigured" | Start Docker (`sudo systemctl start docker`) and check `docker run --rm hello-world`. |
| Browser or curl complains about the certificate | Run `dotnet dev-certs https --trust`, use `curl -k`, or start with the HTTP profile (step 5). |
| Dashboard asks for a token | Use the full `.../login?t=...` address printed in the console. |
| `address already in use` on 7279 / 5079 / 17034 | Another process uses the port: `ss -ltnp \| grep 7279`, stop it. |
| API never becomes *Running* | Open the `api` logs in the Aspire dashboard; most often the database container is still starting or Docker is not reachable. |
| `401` on imports | Log in first (step 6); `403` means the account is not the admin from user-secrets. |
| `429 Too Many Requests` | Rate limit: wait a minute (login is limited to 10 attempts per minute). |

## 11. For developers: new migrations

```bash
dotnet tool restore
dotnet ef migrations add <Name> --project Rezi.Infrastructure --startup-project Rezi.Infrastructure --output-dir Migrations
```
They are applied automatically at the next start (Development environment).
