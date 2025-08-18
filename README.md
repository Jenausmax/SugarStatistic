dotnet ef migrations add initial -c SugarStatisticContext -p SugarStatistic.Migration -s SugarStatisticWeb/

docker buildx build -f ./SugarStatisticWeb/Dockerfile -t jenausmax/sugarstat:latest .
