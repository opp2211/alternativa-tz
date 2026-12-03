FROM eclipse-temurin:21-jdk AS build
WORKDIR /app

COPY . .

RUN sh ./gradlew --no-daemon installDist

FROM eclipse-temurin:21-jre
WORKDIR /app

COPY --from=build /app/build/install/alternativa-tz-server/ ./

EXPOSE 8080
ENTRYPOINT ["/app/bin/alternativa-tz-server"]