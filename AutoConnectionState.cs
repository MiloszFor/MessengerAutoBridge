using AndroidX.Car.App.Connection;
using AndroidX.Lifecycle;

namespace MessengerAutoBridge;

public static class AutoConnectionState
{
    private static readonly object Sync = new();
    private static CarConnection? carConnection;
    private static ConnectionObserver? observer;
    private static int connectionType = CarConnection.ConnectionTypeNotConnected;

    public static int ConnectionType
    {
        get
        {
            lock (Sync)
            {
                return connectionType;
            }
        }
    }

    public static bool IsAndroidAutoConnected => ConnectionType == CarConnection.ConnectionTypeProjection;

    public static event Action<int>? ConnectionChanged;

    public static void Start(Android.Content.Context context)
    {
        lock (Sync)
        {
            if (carConnection is not null)
            {
                return;
            }

            var connection = new CarConnection(context.ApplicationContext ?? context);
            carConnection = connection;
            observer = new ConnectionObserver();
            connection.Type?.ObserveForever(observer);
        }
    }

    private static void SetConnectionState(int newType)
    {
        Action<int>? handler;

        lock (Sync)
        {
            if (connectionType == newType)
            {
                return;
            }

            connectionType = newType;
            handler = ConnectionChanged;
        }

        handler?.Invoke(newType);
    }

    private sealed class ConnectionObserver : Java.Lang.Object, IObserver
    {
        public void OnChanged(Java.Lang.Object? value)
        {
            SetConnectionState(value is Java.Lang.Integer integer
                ? integer.IntValue()
                : CarConnection.ConnectionTypeNotConnected);
        }
    }
}
