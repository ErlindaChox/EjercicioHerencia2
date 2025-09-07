using System;
using System.Linq;
using System.Windows.Forms;
using EjercicioHerencia2.Data;
using EjercicioHerencia2.Models;

namespace EjercicioHerencia2
{
    public class FormInscripcion : Form
    {
        ComboBox cboAlumnos = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 250 };
        ComboBox cboCursos = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 250 };
        Button btnInscribir = new() { Text = "Inscribir Alumno", Width = 180, Height = 36 };
        Label lblRespuesta = new() { AutoSize = false, Width = 520, Height = 60, BorderStyle = BorderStyle.FixedSingle };

        ListView lvInscripciones = new() { View = View.Details, FullRowSelect = true, GridLines = true, Width = 520, Height = 160 };

        public FormInscripcion()
        {
            Text = "Inscripciones";
            Width = 600; Height = 420;

            var p = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5, Padding = new Padding(16) };
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            p.Controls.Add(new Label { Text = "Alumno", AutoSize = true }, 0, 0);
            p.Controls.Add(cboAlumnos, 0, 1);
            p.Controls.Add(new Label { Text = "Curso", AutoSize = true }, 1, 0);
            p.Controls.Add(cboCursos, 1, 1);
            p.Controls.Add(btnInscribir, 0, 2);
            p.SetColumnSpan(lblRespuesta, 2);
            p.Controls.Add(lblRespuesta, 0, 3);

            lvInscripciones.Columns.Add("Alumno", 250);
            lvInscripciones.Columns.Add("Fecha", 180);
            p.SetColumnSpan(lvInscripciones, 2);
            p.Controls.Add(lvInscripciones, 0, 4);
            Controls.Add(p);

            // Semilla mínima de alumnos si no hay
            if (!Repositorio.Alumnos.Any())
            {
                Repositorio.Alumnos.AddRange(new[]
                {
                    new Alumno{Nombre="Erlin",  Carnet="A001", Email="erlin@mail.com"},
                    new Alumno{Nombre="Karen",  Carnet="A002", Email="karen@mail.com"},
                    new Alumno{Nombre="Diego",  Carnet="A003", Email="diego@mail.com"},
                });
            }

            // Bind + auto-refresh al volver al formulario
            BindCombos();
            this.Activated += (s, e) => { BindCombos(); CargarInscripcionesCurso(); };

            btnInscribir.Click += (s, e) => Inscribir();
            cboCursos.SelectedIndexChanged += (s, e) => CargarInscripcionesCurso();
            CargarInscripcionesCurso();
        }

        void BindCombos()
        {
            cboAlumnos.DataSource = null;
            cboAlumnos.DataSource = Repositorio.Alumnos.ToList();
            cboAlumnos.DisplayMember = "Nombre";

            cboCursos.DataSource = null;
            cboCursos.DataSource = Repositorio.Cursos.ToList();
            cboCursos.DisplayMember = "Titulo";
        }

        void Inscribir()
        {
            if (cboAlumnos.SelectedItem is not Alumno a || cboCursos.SelectedItem is not Curso c)
            {
                lblRespuesta.Text = "Selecciona alumno y curso.";
                return;
            }

            Repositorio.Inscripciones.Add(new Inscripcion
            {
                Alumno = a,
                Curso = c,
                Fecha = DateTime.Now
            });

            lblRespuesta.Text = $"OK: {a.Nombre} inscrito en {c.Titulo} — {DateTime.Now:g}";
            CargarInscripcionesCurso();
        }

        void CargarInscripcionesCurso()
        {
            lvInscripciones.Items.Clear();
            if (cboCursos.SelectedItem is not Curso c) return;

            var insc = Repositorio.Inscripciones
                        .Where(i => ReferenceEquals(i.Curso, c))
                        .OrderByDescending(i => i.Fecha)
                        .ToList();

            foreach (var i in insc)
            {
                lvInscripciones.Items.Add(new ListViewItem(new[]
                {
                    i.Alumno?.Nombre ?? "-",
                    i.Fecha.ToString("g")
                }));
            }
        }
    }
}
