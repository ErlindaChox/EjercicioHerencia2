using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EjercicioHerencia2.Data;
using EjercicioHerencia2.Models;

namespace EjercicioHerencia2
{
    public class FormCursosActuales : Form
    {
        TextBox txtBuscar = new() { PlaceholderText = "Buscar por título/categoría/docente..." };
        Button btnBuscar = new() { Text = "Buscar" };
        NumericUpDown numTam = new() { Minimum = 1, Maximum = 50, Value = 6, Width = 70 };
        Button btnAnterior = new() { Text = "Anterior" };
        Button btnSiguiente = new() { Text = "Siguiente" };
        Label lblInfo = new() { AutoSize = true };

        ListView lvCursos = new()
        {
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            Dock = DockStyle.Fill
        };

        int pagina = 1;

        public FormCursosActuales()
        {
            Text = "Cursos actuales";
            Width = 900; Height = 560;

            // Top bar
            var top = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(10) };
            top.Controls.Add(txtBuscar);
            txtBuscar.Width = 480;
            btnBuscar.Left = txtBuscar.Right + 8;
            top.Controls.Add(btnBuscar);
            var lblTam = new Label { Text = "Tamaño pág.:", AutoSize = true, Left = btnBuscar.Right + 16, Top = 6 };
            numTam.Left = lblTam.Right + 6;
            top.Controls.Add(lblTam);
            top.Controls.Add(numTam);
            Controls.Add(top);

            // ListView columnas
            lvCursos.Columns.Add("Título", 220);
            lvCursos.Columns.Add("Modalidad", 100);
            lvCursos.Columns.Add("Docente", 140);
            lvCursos.Columns.Add("Cupo", 70);
            lvCursos.Columns.Add("Próx. sesión", 120);
            Controls.Add(lvCursos);

            // Bottom bar
            var bottom = new Panel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(10) };
            bottom.Controls.Add(lblInfo);
            btnSiguiente.Left = Width - 140;
            btnAnterior.Left = btnSiguiente.Left - 110;
            bottom.Controls.Add(btnAnterior);
            bottom.Controls.Add(btnSiguiente);
            Controls.Add(bottom);

            // Eventos
            btnBuscar.Click += (s, e) => { pagina = 1; Cargar(); };
            numTam.ValueChanged += (s, e) => { pagina = 1; Cargar(); };
            btnAnterior.Click += (s, e) => { pagina--; Cargar(); };
            btnSiguiente.Click += (s, e) => { pagina++; Cargar(); };
            Resize += (s, e) =>
            {
                btnSiguiente.Left = Width - 140;
                btnAnterior.Left = btnSiguiente.Left - 110;
            };

            Cargar();
        }

        void Cargar()
        {
            string q = (txtBuscar.Text ?? "").Trim().ToLower();

            var filtrados = Repositorio.Cursos
                .Where(c =>
                    q == "" ||
                    c.Titulo.ToLower().Contains(q) ||
                    c.Categoria.ToLower().Contains(q) ||
                    (c.Docente?.Nombre?.ToLower().Contains(q) ?? false))
                .OrderBy(c => c.Titulo)
                .ToList();

            int tam = (int)numTam.Value;
            int total = filtrados.Count;
            int totalPag = Math.Max(1, (int)Math.Ceiling(total / (double)tam));
            if (pagina < 1) pagina = 1;
            if (pagina > totalPag) pagina = totalPag;

            var page = filtrados.Skip((pagina - 1) * tam).Take(tam).ToList();

            // Rellenar ListView
            lvCursos.BeginUpdate();
            lvCursos.Items.Clear();
            foreach (var c in page)
            {
                string modalidad =
                    c is CursoPresencial ? "Presencial" :
                    c.GetType().Name.Replace("Curso", "");
                string proxima = c.Sesiones.OrderBy(s => s.Fecha).FirstOrDefault()?.Fecha.ToString("dd/MM/yyyy") ?? "-";

                var it = new ListViewItem(new[]
                {
                    c.Titulo,
                    modalidad,
                    c.Docente?.Nombre ?? "-",
                    c.Cupo.ToString(),
                    proxima
                });
                lvCursos.Items.Add(it);
            }
            lvCursos.EndUpdate();

            lblInfo.Text = $"{tam} registros por página — Página {pagina}/{totalPag} — Total: {total}";
            btnAnterior.Enabled = pagina > 1;
            btnSiguiente.Enabled = pagina < totalPag;
        }
    }
}


