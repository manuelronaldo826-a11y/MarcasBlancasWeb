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
