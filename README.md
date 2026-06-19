# Marcas Blancas Web

Mini aplicación web ASP.NET Core para clasificar productos de marcas blancas, calcular ahorros y mostrar los resultados.

## Flujo recomendado

1. VS Code
2. GitHub
3. Jenkins

## Pasos .NET

```powershell
cd "c:\Users\Manuel\OneDrive\Desktop\ExamenT3_Calidad"

dotnet restore

dotnet build

dotnet test

dotnet publish MarcasBlancasWeb\MarcasBlancasWeb.csproj -c Release -o publish
```

## Uso en Jenkins

El archivo `Jenkinsfile` define un pipeline que:

- restaura dependencias
- compila el proyecto
- ejecuta pruebas
- publica la aplicación

### Ejemplo de pipeline

```groovy
pipeline {
    agent any

    stages {
        stage('Restore') {
            steps {
                bat 'dotnet restore'
            }
        }
        stage('Build') {
            steps {
                bat 'dotnet build --configuration Release'
            }
        }
        stage('Test') {
            steps {
                bat 'dotnet test --configuration Release'
            }
        }
        stage('Publish') {
            steps {
                bat 'dotnet publish MarcasBlancasWeb\\MarcasBlancasWeb.csproj --configuration Release --output publish'
            }
        }
    }

    post {
        success {
            archiveArtifacts artifacts: 'publish/**', fingerprint: true
        }
    }
}
```
