FROM mcr.microsoft.com/dotnet/sdk:8.0
USER root
RUN apt-get update && apt-get install -y --no-install-recommends qpdf && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY . .
RUN dotnet build smoke
CMD ["sh", "test.sh"]
