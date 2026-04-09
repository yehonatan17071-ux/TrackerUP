using System.ServiceModel;
using UserServiceReference;

public class ServiceHelper
{
    private static readonly Lazy<ServiceHelper> _instance = new Lazy<ServiceHelper>(() => new ServiceHelper());
    public static ServiceHelper Instance => _instance.Value;
    private UserServiceClient _userServiceClient;

    public UserServiceClient UserService
    {
        get
        {
            if (_userServiceClient == null ||
                _userServiceClient.State == CommunicationState.Faulted ||
                _userServiceClient.State == CommunicationState.Closed)
            {
                _userServiceClient = CreateUserServiceClient();
            }
            return _userServiceClient;
        }
    }

    private ServiceHelper() { }

    private UserServiceClient CreateUserServiceClient()
    {
        var binding = new BasicHttpBinding
        {
            Security = { Mode = BasicHttpSecurityMode.None },
            MaxReceivedMessageSize = 2147483647,
            MaxBufferSize = 2147483647,
            ReceiveTimeout = TimeSpan.FromMinutes(10),
            SendTimeout = TimeSpan.FromMinutes(10)
        };

        var endpoint = new EndpointAddress("http://localhost:8733/Design_Time_Addresses/WcfService/UserService/");

        if (DeviceInfo.Platform == DevicePlatform.Android)
        {
            endpoint = new EndpointAddress("http://10.23.89.131:8733/Design_Time_Addresses/WcfService/UserService/");
        }
        return new UserServiceClient(binding, endpoint);
    }

    public async Task<TResult?> ExecuteServiceCallAsync<TResult>(Func<Task<TResult>> serviceCall, string operationName = "Service call")
    {
        try
        {
            return await serviceCall();
        }
        catch (CommunicationException ex)
        {
            Console.WriteLine($"{operationName} - Communication error: {ex.Message}");
            return default;
        }
        catch (TimeoutException ex)
        {
            Console.WriteLine($"{operationName} - Timeout: {ex.Message}");
            return default;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{operationName} - Unexpected error: {ex.Message}");
            return default;
        }
    }
    public void CloseConnections()
    {
        CloseConnection(ref _userServiceClient);
    }

    private void CloseConnection<T>(ref T? client) where T : class, ICommunicationObject
    {
        try
        {
            if (client != null)
            {
                if (client.State != CommunicationState.Faulted) { client.Close(); }
                else { client.Abort(); }
                client = null;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error closing connection: {ex.Message}");
            if (client != null)
            {
                client.Abort();
                client = null;
            }
        }
    }
}
