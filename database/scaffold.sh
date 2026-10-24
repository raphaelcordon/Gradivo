#!/usr/bin/env bash
set -euo pipefail

if [[ -z "${GRADIVO_SCAFFOLD_CONNECTION:-}" ]]; then
    echo "Set GRADIVO_SCAFFOLD_CONNECTION to a local PostgreSQL connection string before scaffolding." >&2
    exit 1
fi

repository_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$repository_root"

dotnet tool restore
dotnet ef dbcontext scaffold "$GRADIVO_SCAFFOLD_CONNECTION" Npgsql.EntityFrameworkCore.PostgreSQL \
    --project src/Gradivo.Data \
    --startup-project src/Gradivo.Web \
    --context GradivoDbContext \
    --context-dir Generated \
    --output-dir Generated/Entities \
    --context-namespace Gradivo.Data.Generated \
    --namespace Gradivo.Data.Generated.Entities \
    --no-onconfiguring \
    --no-build \
    --force
