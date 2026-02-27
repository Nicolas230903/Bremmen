using BE;
using DAL.Mapers;
using System.Data;

namespace BLL.Negocio
{
    public class BLL_Rubros
    {
        MP_Rubros obj = new MP_Rubros();

        public int InsertRubros(Rubros rb)
        {
            return obj.InsertRubro(rb);
        }

        public int UpdateRubro(Rubros rb)
        {
            return obj.UpdateRubro(rb);
        }

        public void ImportarRubrosDesdeCSV(DataTable csv)
        {
            List<string> rubros = ObtenerRubrosDesdeCSV(csv);

            foreach (string r in rubros)
            {
                obj.InsertarRubroSiNoExiste(r);
            }
        }

        private List<string> ObtenerRubrosDesdeCSV(DataTable csv)
        {
            HashSet<string> rubros = new HashSet<string>();

            if (!csv.Columns.Contains("Categorías"))
                throw new Exception("El CSV no contiene la columna Categories");

            foreach (DataRow row in csv.Rows)
            {
                string valor = row["Categorías"]?.ToString();

                if (string.IsNullOrWhiteSpace(valor))
                    continue;

                // Puede haber varias categorías separadas por coma
                string[] categorias = valor.Split(',');

                foreach (string cat in categorias)
                {
                    string limpio = cat.Trim();

                    // 1️⃣ Si tiene >>> me quedo con lo último
                    if (limpio.Contains(">>>"))
                        limpio = limpio.Split(new[] { ">>>" }, StringSplitOptions.None).Last();

                    // 2️⃣ Si tiene > normal
                    else if (limpio.Contains(">"))
                        limpio = limpio.Split('>').Last();

                    // 3️⃣ Quitar números y guiones iniciales
                    limpio = System.Text.RegularExpressions.Regex
                        .Replace(limpio, @"^\d+\s*-\s*", "");

                    limpio = limpio.Trim();

                    if (!string.IsNullOrWhiteSpace(limpio))
                        rubros.Add(limpio);
                }
            }

            return rubros.ToList();
        }


        public int DeleteRubro(int id)
        {
            return obj.EliminarProducto(id);
        }
        public DataTable GetRubros()
        {
            return obj.GetRubros();
        }
    }
}
