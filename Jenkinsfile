pipeline {
    agent any

    environment {
        DOTNET_VERSION = '8.0'
        NODE_VERSION   = '20'
    }

    stages {
        stage('Checkout') {
            steps { checkout scm }
        }

        stage('Restore') {
            steps { sh 'dotnet restore ExpensoTrack.sln' }
        }

        stage('Build') {
            steps { sh 'dotnet build ExpensoTrack.sln --configuration Release --no-restore' }
        }

        stage('Test') {
            steps {
                sh 'dotnet test ExpensoTrack.sln --configuration Release --no-build --collect:"XPlat Code Coverage" --results-directory ./coverage'
            }
            post {
                always {
                    publishHTML(target: [allowMissing: true, alwaysLinkToLastBuild: true, keepAll: true, reportDir: 'coverage', reportFiles: 'index.html', reportName: 'Coverage Report'])
                }
            }
        }

        stage('SonarQube Analysis') {
            environment {
                SONAR_TOKEN = credentials('sonar-token')
            }
            steps {
                sh '''
                    dotnet tool install --global dotnet-sonarscanner || true
                    dotnet sonarscanner begin /k:"ExpensoTrack" /d:sonar.host.url="${SONAR_HOST_URL}" /d:sonar.token="${SONAR_TOKEN}"
                    dotnet build ExpensoTrack.sln --configuration Release
                    dotnet sonarscanner end /d:sonar.token="${SONAR_TOKEN}"
                '''
            }
        }

        stage('Veracode SAST') {
            steps {
                sh 'dotnet publish src/ExpensoTrack.API/ExpensoTrack.API.csproj -c Release -o ./publish'
                sh 'zip -r expensotrack.zip ./publish'
                veracode applicationName: 'ExpensoTrack', uploadIncludesPattern: 'expensotrack.zip', scanName: "Build-${BUILD_NUMBER}"
            }
        }

        stage('Docker Build & Push') {
            steps {
                script {
                    def image = docker.build("expensotrack-api:${BUILD_NUMBER}", "-f infrastructure/Dockerfile .")
                    docker.withRegistry('https://ghcr.io', 'github-packages-creds') {
                        image.push()
                        image.push('latest')
                    }
                }
            }
        }

        stage('Deploy to AWS') {
            when { branch 'main' }
            steps {
                withAWS(credentials: 'aws-credentials', region: 'us-east-1') {
                    sh 'aws elasticbeanstalk create-application-version --application-name expensotrack-api --version-label ${BUILD_NUMBER} --source-bundle S3Bucket=expensotrack-deployments,S3Key=api/${BUILD_NUMBER}.zip'
                    sh 'aws elasticbeanstalk update-environment --environment-name expensotrack-api-prod --version-label ${BUILD_NUMBER}'
                    sh 'aws s3 sync frontend/dist/expensotrack/browser s3://expensotrack-frontend-prod --delete'
                    sh 'aws cloudfront create-invalidation --distribution-id ${CLOUDFRONT_DIST_ID} --paths "/*"'
                }
            }
        }
    }

    post {
        success { echo 'Pipeline completed successfully!' }
        failure { echo 'Pipeline failed!' }
    }
}
