namespace LUI.API.Utilitarios
{
    // Dia, mes e horarios previstos (HH:mm) seguem o horario de Brasilia, como no app.
    public static class HorarioBrasilia
    {
        public static readonly TimeZoneInfo Fuso = Carregar();

        public static DateTime Local(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Fuso);

        public static DateTime ParaUtc(DateTime local) =>
            TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), Fuso);

        private static TimeZoneInfo Carregar()
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo"); }
            catch (Exception) { return TimeZoneInfo.CreateCustomTimeZone("BRT", TimeSpan.FromHours(-3), "Brasília", "Brasília"); }
        }
    }
}
