using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace JuegoFormula1
{
    public class ReactionController
    {
        private CancellationTokenSource _cts;
        private readonly Stopwatch _stopwatch = new Stopwatch();
        private readonly Random _rng = new Random();
        private bool _isGo;
        private readonly int _lightsCount = 5;

        /// <summary>
        /// Inicia la secuencia de 5 luces.
        /// Llama a onUpdate(activeIndex, isGo):
        ///   - activeIndex: 0 = ninguna (o todas apagadas), 1..5 = luz coloreada hasta ese índice
        ///   - isGo: true cuando las luces se apagan (momento de salida) y arranca el cronómetro
        /// La quinta luz permanece encendida entre 1 y 3 segundos aleatorios antes de apagarse (go).
        /// </summary>
        public async Task StartSequenceAsync(Action<int, bool> onUpdate, CancellationToken ct = default)
        {
            CancelInternal();
            _cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            var token = _cts.Token;
            _isGo = false;

            try
            {
                // Estado inicial: ninguna coloreada (pero UI las mostrará como "rojo apagado")
                onUpdate?.Invoke(0, false);
                await Task.Delay(300, token);

                // Colorear secuencialmente 1..5
                for (int i = 1; i <= _lightsCount; i++)
                {
                    onUpdate?.Invoke(i, false);
                    await Task.Delay(500, token); // tiempo entre cada luz
                }

                // La quinta luz permanece encendida entre 1 y 3 segundos (aleatorio)
                int randomMs = _rng.Next(1, 4) * 1000; // 1..3 segundos
                await Task.Delay(randomMs, token);

                // Todas se apagan: momento de salida (GO)
                onUpdate?.Invoke(0, true);
                _isGo = true;
                _stopwatch.Reset();
                _stopwatch.Start();

                // Esperar hasta que se cancele (RegisterResponse llamará a CancelInternal)
                await Task.Delay(Timeout.Infinite, token);
            }
            catch (OperationCanceledException)
            {
                // Secuencia cancelada -> indicar estado inactivo
                _isGo = false;
                try { onUpdate?.Invoke(0, false); } catch { }
            }
        }

        /// <summary>
        /// Registrar la respuesta del jugador.
        /// Si la respuesta llega tras el GO devuelve el TimeSpan; si llega antes (falsa salida) devuelve null.
        /// Tras registrar la respuesta la secuencia se cancela.
        /// </summary>
        public TimeSpan? RegisterResponse()
        {
            if (!_isGo)
            {
                // Falsa salida o todavía no llegó el GO
                CancelInternal();
                return null;
            }

            _stopwatch.Stop();
            var elapsed = _stopwatch.Elapsed;
            CancelInternal();
            return elapsed;
        }

        private void CancelInternal()
        {
            try
            {
                if (_cts != null && !_cts.IsCancellationRequested)
                    _cts.Cancel();
            }
            catch { }
            finally
            {
                _cts?.Dispose();
                _cts = null;
                _isGo = false;
            }
        }
    }
}