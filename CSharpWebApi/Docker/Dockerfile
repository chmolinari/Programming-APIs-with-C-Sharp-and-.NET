FROM mcr.microsoft.com/mssql/server:2022-latest

ENV ACCEPT_EULA=Y
ENV MSSQL_PID=Developer
ENV MSSQL_SA_PASSWORD=P4ssw@rd
ENV MSSQL_AGENT_ENABLED=true

ARG CopyDir=/tmp

COPY Automobile.csv ${CopyDir}
COPY CreateDatabase.sql ${CopyDir}
COPY --chmod=755 entrypoint.sh ${CopyDir}

RUN ${CopyDir}/entrypoint.sh