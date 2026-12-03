FROM mcr.microsoft.com/dotnet/sdk:8.0
USER root
RUN ! command -v qpdf
WORKDIR /app
COPY . .
RUN dotnet build smoke
CMD ["sh", "test.sh"]
