.PHONY: run build clean

run:
	clear
	dotnet run --project src/src.csproj

build:
	dotnet build CPot.slnx

clean:
	dotnet clean CPot.slnx
	rm -rf src/bin src/obj
