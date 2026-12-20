using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace LUI.API.Data
{
    // O banco devolve datas "sem fuso" (Kind = Unspecified). Sem este conversor o JSON sairia
    // sem o "Z" no fim e o Angular leria o horario como local, errando em tres horas.
    // Regra do projeto: toda data/hora e gravada e lida em UTC.
    public class DataUtcConverter : ValueConverter<DateTime, DateTime>
    {
        public DataUtcConverter()
            : base(
                gravar => gravar.Kind == DateTimeKind.Utc ? gravar : gravar.ToUniversalTime(),
                ler => DateTime.SpecifyKind(ler, DateTimeKind.Utc))
        {
        }
    }
}
