using System;
using System.Collections.Generic;

namespace Caching.Domain.Settings
{
    /// <summary>
    /// Padrão de Settings das aplicações 
    /// </summary>
    public class Settings
    {
        /// <summary>
        /// Configurações do Serilog
        /// </summary>
        public SerilogSettings Serilog { get; set; }

        /// <summary>
        /// Configurações de ConnectionStrings
        /// </summary>
        public ConnectionStringSettings ConnectionStrings { get; set; }

        /// <summary>
        ///  Lista de configurações das ExternalServices
        /// </summary>
        public IList<ExternalServicesSettings> ExternalServices { get; set; }

        /// <summary>
        /// Lista de configurações de ServiceBuses
        /// </summary>
        public IList<ServiceBusSettings> ServiceBus { get; set; }

        /// <summary>
        /// Lista de configurações de EventHub
        /// </summary>
        public IList<EventHubSettings> EventHub { get; set; }

        /// <summary>
        /// Lista de configurações de Authorizations Server's
        /// </summary>
        public IList<AuthorizationServerSettings> AuthorizationServer { get; set; }

        /// <summary>
        /// Configurações do OpenTelemetry
        /// </summary>
        public OpenTelemetrySettings OpenTelemetry { get; set; }

        /// <summary>
        /// Configurações de cache
        /// </summary>
        public CacheSettings Cache { get; set; }

        /// <summary>
        /// Configurações especificas da aplicação
        /// </summary>
        public InternalSettings Internal { get; set; }
    }

    public class ConnectionStringSettings
    {
        /// <summary>
        /// Lista de configurações do SqlServer
        /// </summary>
        public IList<ConnectionStringDefaultSettings> SqlServer { get; set; }

        /// <summary>
        /// Lista de configurações do MongoDb
        /// </summary>
        public IList<ConnectionStringDefaultSettings> MongoDb { get; set; }

        /// <summary>
        /// Lista de configurações do Redis
        /// </summary>
        public IList<ConnectionStringDefaultSettings> Redis { get; set; }

        /// <summary>
        /// Lista de configurações do AzureBlob
        /// </summary>
        public IList<ConnectionStringDefaultSettings> AzureBlob { get; set; }
    }

    /// <summary>
    /// Configurações do Serilog
    /// </summary>
    public class SerilogSettings
    {
        /// <summary>
        /// Define a lista dos usings do serilog, ex. ["Serilog.Sinks.Console", "Serilog.Sinks.Dynatrace"]
        /// </summary>
        public IList<string> Using { get; set; }

        /// <summary>
        /// Define o MinimumLevel dos log's
        /// </summary>
        public SerilogMinimumLevelSettings MinimumLevel { get; set; }

        /// <summary>
        /// Define a lista de Enrich do Serilog, ex. [ "WithProcessId"]
        /// </summary>
        public IList<string> Enrich { get; set; }

        /// <summary>
        /// Define as configurações individuais dos WriteTo, ex. "Name": "Console",  "Name": "Dynatrace",
        /// </summary>
        public IList<SerilogWriteToSettings> WriteTo { get; set; }
    }

    /// <summary>
    /// Define as propriedades do MinimumLevel de log's
    /// </summary>
    public class SerilogMinimumLevelSettings
    {
        /// <summary>
        /// Define o default e os Overrides de MinimumLevel dos log's
        /// </summary>
        public string Default { get; set; }

        /// <summary>
        /// Defines as propriedades do Override MinimumLevel dos log's
        /// </summary>
        public SerilogOverrideSerilogSettings Override { get; set; }
    }

    /// <summary>
    /// Configurações das propriedades do Override do Serilog
    /// </summary>
    public class SerilogOverrideSerilogSettings
    {
        /// <summary>
        /// Define a propriedade de override Microsoft
        /// </summary>
        public string Microsoft { get; set; }

        /// <summary>
        /// Define a propriedade do override do sistema
        /// </summary>
        public string System { get; set; }
    }

    /// <summary>
    /// Define as configurações para o WriteTo do Serilog
    /// </summary>
    public class SerilogWriteToSettings
    {
        /// <summary>
        /// Define o nome da propriedade WriteTo
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Configurações dos argumentos do WriteToSerilog
        /// </summary>
        public SerilogArgsSettings Args { get; set; }
    }

    /// <summary>
    /// Configurações do Argumentos do Serilog
    /// </summary>
    public class SerilogArgsSettings
    {
        /// <summary>
        /// Define o argumento OutputTemplate do Serilog
        /// </summary>
        public string OutputTemplate { get; set; }

        /// <summary>
        /// Define o argumento Theme do Serilog
        /// </summary>
        public string Theme { get; set; }

        /// <summary>
        /// Define o argumento AccessToken do Serilog
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// Define o argumento IngestUrl do Serilog
        /// </summary>
        public string IngestUrl { get; set; }

        /// <summary>
        /// Define o argumento ApplicationID do Serilog
        /// </summary>
        public string ApplicationID { get; set; }

        /// <summary>
        /// Define o argumento RestrictedToMinimumLevel do Serilog
        /// </summary>
        public string RestrictedToMinimumLevel { get; set; }
    }

    public class ExternalServicesSettings : UrlsBaseSettings
    {
        /// <summary>
        /// Define os EndPoints da api
        /// </summary>
        public Dictionary<string, string> EndPoints { get; set; }

        /// <summary>
        /// Define as configurações do Authorization Client
        /// </summary>
        public AuthorizationClientSettings AuthorizationClient { get; set; }
    }

    public class EventHubsSettings
    {
        /// <summary>
        /// Define o Nome do topico do EventHub
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Define o Path do topico do EventHub
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// Define o Nome do Container para o consumo de mensagens
        /// </summary>
        public string ContainerName { get; set; }

        /// <summary>
        /// Define o Nome do Grupo para o consumo de mensagens
        /// </summary>
        public string ConsumerGroup { get; set; }

        /// <summary>
        /// Define os parametros para o redelivery
        /// </summary>
        public ResilienceSettings Redelivery { get; set; }
    }

    public class ServiceBusSettings : BaseSettings
    {
        /// <summary>
        /// Define o TimeSpan que especifica quanto tempo a operação das mensagens deve ser concluída antes do tempo limite.
        /// </summary>
        public int OperationTimeout { get; set; }

        /// <summary>
        /// Define o número de mensagens concorrentes.
        /// </summary>
        public int ConcurrencyLimit { get; set; }

        /// <summary>
        /// Define a Lista das configurações dos topicos do ServiceBus
        /// </summary>
        public IList<ServiceBusTopicSettings> Topics { get; set; }

        /// <summary>
        /// Define a Lista das configurações das filas do ServiceBus
        /// </summary>
        public IList<ServiceBusQueueSettings> Queues { get; set; }
    }

    public class EventHubSettings : BaseSettings
    {
        /// <summary>
        /// Define a Lista das configurações dos topicos do EventHub
        /// </summary>
        public IList<EventHubsSettings> EventHubs { get; set; }

        /// <summary>
        /// Define as Configurações das connectionstring do azure blob
        /// </summary>
        public string AzureBlob { get; set; }
    }

    /// <summary>
    /// Configuração de Polly e Redelivery
    /// </summary>
    public class ResilienceSettings
    {
        /// <summary>
        /// Define o numero de retentativas
        /// </summary>
        public int Retries { get; set; }

        /// <summary>
        /// Define o Timeout em segundos
        /// </summary>
        public int TimeoutSeconds { get; set; }

        /// <summary>
        /// Define o intervalo em segundos entre as retentativas
        /// </summary>
        public int RetryIntervalSeconds { get; set; }

        /// <summary>
        /// Define a lista de intervalo em segundos entre as retentativas
        /// </summary>
        public IList<int> RetryIntervalSecondsList { get; set; }

        /// <summary>
        /// Define intervalo minimo em segundos entre as retentativas
        /// </summary>
        public int MinimumIntervalSeconds { get; set; }

        /// <summary>
        /// Define intervalo maximo em segundos entre as retentativas
        /// </summary>
        public int MaximumIntervalSeconds { get; set; }

        /// <summary>
        /// Define intervalo delta em segundos entre as retentativas
        /// </summary>
        public int IntervalDeltaSeconds { get; set; }
    }

    public class ServiceBusBaseSettings
    {
        /// <summary>
        /// Define o Nome da fila do ServiceBus
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Define o Path da fila do ServiceBus
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// Define o Nome da subscricao do ServiceBus
        /// </summary>
        public string SubscriptionName { get; set; }

        /// <summary>
        /// Define o Número de mensagens enviadas ao consumidor ao mesmo tempo, pode ser especificado através do valor da contagem de pré-busca. O valor da contagem de pré-busca é usado para obter o máximo possível dos consumidores.
        /// </summary>
        public int PrefetchCount { get; set; }

        /// <summary>
        /// Define a carga útil em uma mensagem, ou um comando ou consulta que uma mensagem transmite a um receptor, está quase sempre sujeita a alguma forma de prazo de expiração no nível do aplicativo. Após esse prazo, o conteúdo não é mais entregue ou a operação solicitada não é mais executada.
        /// </summary>
        public int MinutesToDefaultMessageTimeToLive { get; set; }

        /// <summary>
        /// Define a exclusão automática em modo inativo permite especificar um intervalo inativo após o qual uma fila ou assinatura de tópico será excluída automaticamente. O intervalo é redefinido quando uma mensagem é adicionada ou removida da assinatura. A duração mínima é de 5 minutos.
        /// </summary>
        public int MinutesToAutoDeleteOnIdle { get; set; }

        /// <summary>
        /// Define a quantidade de threads executadas em paralelo no consumidor.
        /// </summary>
        public int ConcurrentMessageLimit { get; set; }

        /// <summary>
        /// Permite desabilitar as criações default dentro dos tópicos nos consumidores do masstransit.
        /// </summary>
        public bool ConfigureConsumeTopology { get; set; }

        /// <summary>
        /// Permite habilitar particionamentos.
        /// </summary>
        public bool EnablePartitioning { get; set; }

        /// <summary>
        /// Define o Redelivery
        /// </summary>
        public ResilienceSettings Redelivery { get; set; }

        /// <summary>
        /// Define o tamanho máximo em megabytes para a fila ou tópico.
        /// </summary>
        public long MaxSizeInMegabytes { get; set; } = 1024;

        /// <summary>
        /// Permite habilitar operações em lote.
        /// </summary>
        public bool EnableBatchedOperations { get; set; } = true;

        /// <summary>
        /// Define a detecção de duplicidade para ajudar a controlar a MessageId pela aplicação de todas as mensagens
        /// </summary>
        public bool RequiresDuplicateDetection { get; set; } = false;
    }

    public class ServiceBusTopicSettings : ServiceBusBaseSettings { }

    public class ServiceBusQueueSettings : ServiceBusBaseSettings
    {
        /// <summary>
        /// Define o valor padrão em minutos para a duração do bloqueio, o default é 1 minuto. Você pode especificar um valor diferente para a duração do bloqueio no nível da fila ou da assinatura.
        /// </summary>
        public int MinutesToLockDuration { get; set; }

        /// <summary>
        /// Define a detecção em minutos das duplicidades para ajuda a controlar a MessageId pela aplicação de todas as mensagens enviadas para uma fila ou tópico durante um intervalo especificado
        /// </summary>
        public int MinutesToDuplicateDetection { get; set; }
    }

    /// <summary>
    /// Configuração da interface de usuario do healthcheck
    /// </summary>
    public class AuthorizationServerSettings : UrlsBaseSettings
    {
        /// <summary>
        /// Define a lista de Issuers
        /// </summary>
        public IList<string> Issuers { get; set; }

        /// <summary>
        /// Define a url do Authorization Server
        /// </summary>
        public string AuthorityUrl { get; set; }

        /// <summary>
        /// Define o SecretKey do Authorization Server
        /// </summary>
        public string SecretKey { get; set; }

        /// <summary>
        /// Define o ClientId do Authorization Server
        /// </summary>
        public string ClientId { get; set; }
    }

    /// <summary>
    /// Configurações do Authorization Client 
    /// </summary>
    public class AuthorizationClientSettings
    {
        /// <summary>
        /// Define o nome do usuário da Authorization
        /// </summary>
        public string User { get; set; }

        /// <summary>
        /// Define a senha da Authorization
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Define o SecretKey da Authorization
        /// </summary>
        public string SecretKey { get; set; }

        /// <summary>
        /// Define o ClientId da Authorization
        /// </summary>
        public string ClientId { get; set; }
    }

    public class UrlsBaseSettings
    {
        /// <summary>
        /// Define o nome da aplicação
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Define o Url da aplicação 
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Path da api infra
        /// </summary>
        public string InfraPath { get; set; }

        /// <summary>
        /// Habilita o health para a api
        /// </summary>
        public bool Health { get; set; }

        /// <summary>
        /// Define o valor do http timeout, valor default é 100 segundos
        /// </summary>
        public int HttpConnectionTimeoutSeconds { get; set; }

        /// <summary>
        /// Define o Polly
        /// </summary>
        public ResilienceSettings Polly { get; set; }
    }

    public class ConnectionStringDefaultSettings : BaseSettings { }
    public class BaseSettings
    {
        /// <summary>
        /// Define o nome do servico
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Define a ConnectionString do servico
        /// </summary>
        public string ConnectionString { get; set; }
    }

    /// <summary>
    /// Configurações do OpenTelemetry
    /// </summary>
    public class OpenTelemetrySettings
    {
        /// <summary>
        /// Define o ServiceName do OpenTelemetry
        /// </summary>
        public string ServiceName { get; set; }

        /// <summary>
        /// Define o MinimumLogLevel do OpenTelemetry
        /// </summary>
        public string MinimumLogLevel { get; set; }

        /// <summary>
        /// Define o TracesEndpoint do OpenTelemetry
        /// </summary>
        public string TracesEndpoint { get; set; }

        /// <summary>
        /// Define o MetricsEndpoint do OpenTelemetry
        /// </summary>
        public string MetricsEndpoint { get; set; }

        /// <summary>
        /// Define o LogsEndpoint do OpenTelemetry
        /// </summary>
        public string LogsEndpoint { get; set; }

        /// <summary>
        /// Define o ExporterToken do OpenTelemetry
        /// </summary>
        public string ExporterToken { get; set; }

        /// <summary>
        /// Define se as métricas estão habilitadas
        /// </summary>
        public bool EnableMetrics { get; set; }
    }

    /// <summary>
    /// Define as configurações de cache da aplicação
    /// </summary>
    public class CacheSettings
    {
        /// <summary>
        /// Habilita cache da aplicação
        /// </summary>
        public string Enable { get; set; }

        /// <summary>
        /// Define o TtlDefault em segundos do cache da aplicação
        /// </summary>
        public int TtlDefaultSeconds { get; set; }

        /// <summary>
        /// Define o CacheType do cache da aplicação
        /// </summary>
        public string CacheType { get; set; }
    }

    /// <summary>
    /// Define as configurações especificas da aplicação
    /// </summary>
    public class InternalSettings
    {
        /// <summary>
        /// Define o nome da aplicação
        /// </summary>
        public string ApplicationName { get; set; }

        /// <summary>
        /// Define o guid do sid da aplicação
        /// </summary>
        public Guid SidGuid { get; set; }

        /// <summary>
        /// Define o id do sid da aplicação
        /// </summary>
        public int SidId { get; set; }

        /// <summary>
        /// Configurações dinâmicas da aplicação
        /// </summary>
        public dynamic Dynamic { get; set; }
    }
}
