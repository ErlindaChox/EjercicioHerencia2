using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EjercicioHerencia2.Models;
using EjercicioHerencia2.Data;

namespace EjercicioHerencia2
{
    public class FormNuevoCurso : Form
    {
        TextBox txtTitulo = new() { PlaceholderText = "Título" };
        TextBox txtCategoria = new() { PlaceholderText = "Categoría" };
        NumericUpDown numCupo = new() { Minimum = 1, Maximum = 999, Value = 20 };
        NumericUpDown numCosto = new() { Minimum = 0, Maximum = 100000, DecimalPlaces = 2, Value = 100 };

        ComboBox cboTipo = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        ComboBox cboDocente = new() { DropDownStyle = ComboBoxStyle.DropDownList };

        // Presencial
        TextBox txtCampus = new() { PlaceholderText = "Campus" };
        TextBox txtSalon = new() { PlaceholderText = "Salón" };
        // Virtual (opcional)
        TextBox txtPlataforma = new() { PlaceholderText = "Plataforma (Zoom/Teams…)" };
        TextBox txtEnlace = new() { PlaceholderText = "Enlace (https://…)" };

        Button btnCrear = new() { Text = "Crear", Height = 36 };

        public FormNuevoCurso()
        {
            Text = "Nuevo Curso";
            Width = 520; Height = 420;
            var p = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 2, RowCount = 7 };
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            Controls.Add(p);

            // fila 1
            p.Controls.Add(txtTitulo, 0, 0);
            p.Controls.Add(txtCategoria, 1, 0);
            // fila 2
            p.Controls.Add(numCupo, 0, 1);
            p.Controls.Add(numCosto, 1, 1);
            // fila 3
            cboTipo.Items.AddRange(new[] { "Presencial", "Virtual" });
            cboTipo.SelectedIndex = 0;
            p.Controls.Add(cboTipo, 0, 2);

            // Docentes demo si no hay
            if (!Repositorio.Docentes.Any())
                Repositorio.Docentes.AddRange(new[]
                {
                    new Docente{Nombre="Ana",  Especialidad="Diseño"},
                    new Docente{Nombre="Luis", Especialidad="Programación"},
                    new Docente{Nombre="Marta",Especialidad="Marketing"},
                });

            cboDocente.DataSource = Repositorio.Docentes.ToList();
            cboDocente.DisplayMember = "Nombre";
            p.Controls.Add(cboDocente, 1, 2);

            // fila 4 (presencial / virtual)
            var pnlPresencial = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true };
            pnlPresencial.Controls.Add(txtCampus);
            pnlPresencial.Controls.Add(txtSalon);
            p.Controls.Add(pnlPresencial, 0, 3);
            p.SetColumnSpan(pnlPresencial, 2);

            var pnlVirtual = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, Visible = false };
            pnlVirtual.Controls.Add(txtPlataforma);
            pnlVirtual.Controls.Add(txtEnlace);
            p.Controls.Add(pnlVirtual, 0, 4);
            p.SetColumnSpan(pnlVirtual, 2);

            // fila 6: botón
            p.Controls.Add(new Label(), 0, 5); 
            p.Controls.Add(btnCrear, 1, 5);

            
            cboTipo.SelectedIndexChanged += (s, e) =>
            {
                bool esPresencial = cboTipo.SelectedIndex == 0;
                pnlPresencial.Visible = esPresencial;
                pnlVirtual.Visible = !esPresencial;
            };

            btnCrear.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTitulo.Text))
                {
                    MessageBox.Show("Ingresa el título.");
                    return;
                }
                if (cboDocente.SelectedItem is not Docente docenteSel)
                {
                    MessageBox.Show("Selecciona un docente.");
                    return;
                }

                Curso nuevo;
                if (cboTipo.SelectedIndex == 0) // Presencial
                {
                    nuevo = new CursoPresencial
                    {
                        Titulo = txtTitulo.Text.Trim(),
                        Categoria = txtCategoria.Text.Trim(),
                        Cupo = (int)numCupo.Value,
                        Costo = numCosto.Value,
                        Docente = docenteSel,
                        Campus = txtCampus.Text.Trim(),
                        Salon = txtSalon.Text.Trim()
                    };
                }
                else // Virtual (si creaste CursoVirtual)
                {
                    nuevo = new CursoVirtual
                    {
                        Titulo = txtTitulo.Text.Trim(),
                        Categoria = txtCategoria.Text.Trim(),
                        Cupo = (int)numCupo.Value,
                        Costo = numCosto.Value,
                        Docente = docenteSel,
                        Plataforma = string.IsNullOrWhiteSpace(txtPlataforma.Text) ? "Zoom" : txtPlataforma.Text.Trim(),
                        Enlace = txtEnlace.Text.Trim()
                    };
                }

                Repositorio.Cursos.Add(nuevo);
                MessageBox.Show("Curso creado correctamente.");
                Close(); // cerrar al crear
            };
        }
    }
}
