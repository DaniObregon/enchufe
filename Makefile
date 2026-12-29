.PHONY: dev build test migration

dev: ## Start everything
	dotnet run --project src/Enchufe.AppHost --launch-profile https

build:
	dotnet build

test:
	dotnet test

migration: ## make migration name=NameOfTheChange
	dotnet ef migrations add $(name) --project src/Enchufe.Infrastructure --output-dir Migrations
