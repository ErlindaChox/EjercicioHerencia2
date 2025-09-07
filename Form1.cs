using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EjercicioHerencia2.Models;
using EjercicioHerencia2.Data;

namespace EjercicioHerencia2
{
    public partial class Form1 : Form
    {
        private readonly Panel pnlTop = new() { Dock = DockStyle.Top, Height = 60, Padding = new Padding(12) };
        private readonly Button btnActuales = new() { Text = "Cursos actuales", Width = 150, Height = 36 };
        private readonly Button btnInsc = new() { Text = "Inscripción", Width = 150, Height = 36 };

        private readonly ListBox lstCursos = new();
        private readonly Button btnAcceso = new() { Text = "Ver acceso", Width = 120, Height = 36 };

        public Form1()
        {
            InitializeComponent();

            Text = "Gestión de Cursos Libres";
            IsMdiContainer = true;
            ClientSize = new Size(980, 640);

            // Barra superior
            Controls.Add(pnlTop);
            pnlTop.Controls.Add(btnActuales);
            btnInsc.Left = btnActuales.Right + 12;
            pnlTop.Controls.Add(btnInsc);

            btnActuales.Click += (s, e) => OpenChild(() => new FormCursosActuales());
            btnInsc.Click += (s, e) => OpenChild(() => new FormInscripcion());

            // Vista rápida
            lstCursos.Location = new Point(16, pnlTop.Bottom + 16);
            lstCursos.Size = new Size(520, 400);
            lstCursos.DisplayMember = nameof(Curso.Titulo);
            Controls.Add(lstCursos);

            btnAcceso.Location = new Point(lstCursos.Right + 16, lstCursos.Top);
            btnAcceso.Click += (s, e) =>
            {
                if (lstCursos.SelectedItem is Curso c) MessageBox.Show(c.GenerarAcceso(), "Acceso");
                else MessageBox.Show("Selecciona un curso primero.");
            };
            Controls.Add(btnAcceso);

            // Semilla mínima
            if (!Repositorio.Docentes.Any())
            {
                Repositorio.Docentes.AddRange(new[]
                {
                    new Docente{Nombre="Ana",  Especialidad="Diseño"},
                    new Docente{Nombre="Luis", Especialidad="Programación"},
                    new Docente{Nombre="Marta",Especialidad="Marketing"},
                });
            }
            if (!Repositorio.Cursos.Any())
            {
                Repositorio.Cursos.AddRange(new[]
                {
                    new CursoPresencial { Titulo="Matemáticas", Categoria="Ciencias", Cupo=20, Costo=100m, Campus="Central", Salon="A1", Docente=Repositorio.Docentes.First() },
                    new CursoPresencial { Titulo="C# desde cero", Categoria="Tecnología", Cupo=25, Costo=0m, Campus="Norte", Salon="B2", Docente=Repositorio.Docentes.Skip(1).First() },
                    new CursoPresencial { Titulo="Marketing Digital", Categoria="Negocios", Cupo=22, Costo=180m, Campus="Sur", Salon="D1", Docente=Repositorio.Docentes.Skip(2).First() }
                });
            }

            RefrescarLista();

            // Si el Designer tenía enganchado el Load, este método evita error
            this.Load += Form1_Load;
        }

        private void RefrescarLista()
        {
            lstCursos.DataSource = null;
            lstCursos.DataSource = Repositorio.Cursos.ToList();
            if (lstCursos.Items.Count > 0) lstCursos.SelectedIndex = 0;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            // Abre por defecto cursos actuales si quieres:
            // OpenChild(() => new FormCursosActuales());
        }

        private void OpenChild(Func<Form> factory)
        {
            var next = factory();
            var existing = MdiChildren.FirstOrDefault(f => f.GetType() == next.GetType());
            if (existing != null)
            {
                existing.BringToFront();
                existing.Focus();
                next.Dispose();
                return;
            }
            next.MdiParent = this;
            next.StartPosition = FormStartPosition.CenterParent;
            next.Show();
        }
    }
}
