using System;
using System.Threading;
using System.Threading.Tasks;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;

namespace RPGzin.Online
{
    internal sealed class E3Relay
    {
        const string ConnectionType = "dtls";
        static readonly SemaphoreSlim AuthenticationGate = new SemaphoreSlim(1, 1);

        internal RelayServerData Data { get; }
        internal string JoinCode { get; }
        internal E3Capacity HostCapacity { get; }
        internal string Region { get; }

        E3Relay(RelayServerData data, string joinCode, E3Capacity hostCapacity, string region)
        {
            Data = data;
            JoinCode = joinCode;
            HostCapacity = hostCapacity;
            Region = region;
        }

        internal static async Task<IRelayService> AuthenticateAsync(CancellationToken cancellation)
        {
            await AuthenticationGate.WaitAsync(cancellation);
            try
            {
                if (UnityServices.State != ServicesInitializationState.Initialized)
                    await UnityServices.InitializeAsync();
                cancellation.ThrowIfCancellationRequested();
                if (!AuthenticationService.Instance.IsSignedIn)
                    await AuthenticationService.Instance.SignInAnonymouslyAsync();
                cancellation.ThrowIfCancellationRequested();
                return RelayService.Instance;
            }
            finally
            {
                AuthenticationGate.Release();
            }
        }

        internal static async Task<E3Relay> PrepareAsync(IRelayService service, E3Capacity hostCapacity,
            string joinCode, CancellationToken cancellation)
        {
            cancellation.ThrowIfCancellationRequested();
            if (hostCapacity != null)
            {
                var allocation = await service.CreateAllocationAsync(hostCapacity.RelayGuestConnections);
                cancellation.ThrowIfCancellationRequested();
                string code = await service.GetJoinCodeAsync(allocation.AllocationId);
                cancellation.ThrowIfCancellationRequested();
                if (string.IsNullOrWhiteSpace(code)) throw new InvalidOperationException("Resposta Relay sem código.");
                return new E3Relay(AllocationUtils.ToRelayServerData(allocation, ConnectionType), code, hostCapacity, allocation.Region);
            }

            if (string.IsNullOrWhiteSpace(joinCode)) throw new ArgumentException(nameof(joinCode));
            string codeToJoin = joinCode.Trim().ToUpperInvariant();
            var joined = await service.JoinAllocationAsync(codeToJoin);
            cancellation.ThrowIfCancellationRequested();
            return new E3Relay(AllocationUtils.ToRelayServerData(joined, ConnectionType), null, null, joined.Region);
        }
    }
}
