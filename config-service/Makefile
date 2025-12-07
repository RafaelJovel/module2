.PHONY: build test run migrate clean restore help

help:
	@echo "Available targets:"
	@echo "  build    - Build the solution"
	@echo "  test     - Run all tests"
	@echo "  run      - Run the API"
	@echo "  migrate  - Run database migrations"
	@echo "  clean    - Clean build artifacts"
	@echo "  restore  - Restore NuGet packages"

build:
	dotnet build ConfigService.sln

test:
	dotnet test ConfigService.sln --no-build --verbosity normal

run:
	dotnet run --project ConfigService.Api/ConfigService.Api.csproj

migrate:
	@echo "Migrations run automatically on startup. Use 'make run' to apply migrations."

clean:
	dotnet clean ConfigService.sln
	find . -name "bin" -o -name "obj" | xargs rm -rf

restore:
	dotnet restore ConfigService.sln
