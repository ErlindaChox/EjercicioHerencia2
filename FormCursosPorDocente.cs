using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EjercicioHerencia2.Data;
using EjercicioHerencia2.Models;

namespace EjercicioHerencia2
{
    public class FormCursosPorDocente : Form
    {
        ComboBox cboDocente = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
        Button btnBuscar = new() { Text = "Buscar", Width = 100 };
        FlowLayoutPanel pnlResultados = new() { Dock = DockStyle.Fill, AutoScroll = true, WrapContents = false, FlowDirection = FlowDirection.TopDown };

        public FormCursosPorDocente()
        {
            Text = "Cursos por Docente";
            Width = 800; Height = 500;

            var top = new Panel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(12) };
            top.Controls.Add(cboDocente);
            btnBuscar.Left = cboDocente.Right + 12;
            top.Controls.Add(btnBuscar);
            Controls.Add(top);
            Controls.Add(pnlResultados);

            // Datos demo de sesiones si no hay
            foreach (var c in Repositorio.Cursos.Where(c => !c.Sesiones.Any()))
            {
                c.Sesiones.AddRange(new[]
                {
                    new Sesion{Fecha = DateTime.Today.AddDays(1),  Tema="Sesión #1"},
                    new Sesion{Fecha = DateTime.Today.AddDays(3),  Tema="Sesión #2"},
                    new Sesion{Fecha = DateTime.Today.AddDays(5),  Tema="Sesión #3"},
                });
            }

            cboDocente.DataSource = Repositorio.Docentes.ToList();
            cboDocente.DisplayMember = "Nombre";

            btnBuscar.Click += (s, e) => Cargar();
        }

        void Cargar()
        {
            pnlResultados.Controls.Clear();
            if (cboDocente.SelectedItem is not Docente d)
            {
                MessageBox.Show("Selecciona un docente.");
                return;
            }

            var cursos = Repositorio.Cursos
                .Where(c => c.Docente?.Nombre == d.Nombre)
                .OrderBy(c => c.Titulo)
                .ToList();

            if (!cursos.Any())
            {
                pnlResultados.Controls.Add(new Label { Text = "Sin cursos para este docente.", AutoSize = true });
                return;
            }

            foreach (var curso in cursos)
            {
                // título del curso
                var titulo = new Label
                {
                    Text = curso.Titulo,
                    Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold),
                    AutoSize = true,
                    Padding = new Padding(0, 8, 0, 4)
                };
                pnlResultados.Controls.Add(titulo);

                // panel de tarjetas de sesiones
                var flow = new FlowLayoutPanel
                {
                    FlowDirection = FlowDirection.LeftToRight,
                    AutoSize = true,
                    WrapContents = true,
                    Padding = new Padding(4, 0, 4, 12)
                };

                foreach (var s in curso.Sesiones.OrderBy(x => x.Fecha))
                {
                    var card = new Panel { Width = 150, Height = 80, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(6) };
                    card.Controls.Add(new Label { Text = s.Tema, AutoSize = false, Width = 140, Left = 5, Top = 6 });
                    card.Controls.Add(new Label { Text = s.Fecha.ToString("d MMM yyyy"), AutoSize = true, Left = 5, Top = 30 });
                    flow.Controls.Add(card);
                }

                pnlResultados.Controls.Add(flow);
                // separador
                pnlResultados.Controls.Add(new Label { BorderStyle = BorderStyle.Fixed3D, AutoSize = false, Width = 720, Height = 2 });
            }
        }
    }
}

