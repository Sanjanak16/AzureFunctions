using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AzureFunctionsDemo;

public class Function2
{
    private readonly ILogger<Function2> _logger;
    private IConfiguration _configuration;
    
    public Function2(ILogger<Function2> logger, IConfiguration configuration)
    {
        _logger = logger;        
        _configuration = configuration;
    }

    [Function("GetAllUsers")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get", Route = "user/getallusers")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Harshal Jain, Neil Donald");
    }

    [Function("GetExternalServiceURL")]
    public IActionResult GetExternalServiceURL([HttpTrigger(AuthorizationLevel.Function, "get", Route = "externalservice/getexternalserviceurl")] HttpRequest req)
    {
        var externalServiceUrl = Environment.GetEnvironmentVariable("SomeExternalService");
        return new OkObjectResult(externalServiceUrl);
    }

    [Function("WorkWithSqlDBConnectionString")]
    public IActionResult WorkWithSqlDBConnectionString([HttpTrigger(AuthorizationLevel.Function, "get", Route = "connectionstring/getsqlconnectionstring")] HttpRequest req)
    {
        var sqlConnectionString = _configuration.GetConnectionString("SqlConnectionString");
        return new OkObjectResult(sqlConnectionString);
    }

}
