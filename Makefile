.PHONY: dev build test

dev: ## Arranca todo
	dotnet run --project src/Enchufe.AppHost --launch-profile https

build:
	dotnet build

test:
	dotnet test
