FROM mcr.microsoft.com/dotnet/runtime-deps:10.0-bookworm-slim
WORKDIR /app
ARG BIN_NAME=TelegramGroupManagementBot
ARG TARGETARCH
COPY out/linux-${TARGETARCH}/ /app/
RUN chmod +x /app/${BIN_NAME}
EXPOSE 2002
ENTRYPOINT ["/app/TelegramGroupManagementBot"]