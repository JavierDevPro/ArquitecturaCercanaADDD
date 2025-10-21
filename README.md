# PROYECTO DDD



##  PASO A PASO PARA HACER UN PROYECTO de 0:

Hay que crear primero la infraestructura que por lo general se hace de la siguiente forma

        dotnet new sln -n solution
        dotnet new webapi -n apiweb.Api
        dotnet new classlib -n apiweb.Application
        dotnet new classlib -n apiweb.Domain
        dotnet new classlib -n apiweb.Infrastructure

Luego hay que conectar las aplicaciones:

        dotnet sln add apiweb.Api apiweb.Application apiweb.Domain apiweb.Infrastructure

Luego hay que conectar las referencias tienen que ser en orden y sin tocar Domain para que no dependa de nadie:

        dotnet add apiweb.Api reference apiweb.Application
        dotnet add apiweb.Application reference apiweb.Domain
        dotnet add apiweb.Infrastructure reference apiweb.Application

Comando para eliminar referencia en caso de error:

        dotnet remove ./apiweb.Application/apiweb.Application.csproj reference ../apiweb.Infrastructure/apiweb. Infrastructure.csproj

En Primera instancia como buena practica eliminar los archivos residuales que se crean al ejecutar las new class luego empezar a desarrollar finalmente
empezando por los modelos.

antes de empezar una breve explicacion de como funcionan los modelos y porque 

Comando adecuado para correr la api:

        dotnet run --project apiweb.Api
