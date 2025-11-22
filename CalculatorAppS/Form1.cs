using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        // Variables para guardar los números y la operación
        Double resultValue = 0;
        String operationPerformed = "";
        bool isOperationPerformed = false;
        TextBox display;

        public Form1()
        {
            InitializeUI(); // Inicia la interfaz gráfica
        }

        private void InitializeUI()
        {
            // 1. Configuración de la Ventana
            this.Text = "Calculadora";
            this.Size = new Size(300, 430);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // 2. La Pantalla (TextBox)
            display = new TextBox();
            display.Location = new Point(15, 20);
            display.Size = new Size(255, 50);
            display.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            display.TextAlign = HorizontalAlignment.Right;
            display.Text = "0";
            display.ReadOnly = true; // No se puede escribir con teclado, solo botones
            this.Controls.Add(display);

            // 3. Crear los Botones automáticamente con un bucle
            // Lista de botones en orden
            string[] buttons = {
                "7", "8", "9", "/",
                "4", "5", "6", "*",
                "1", "2", "3", "-",
                "C", "0", "=", "+"
            };

            int x = 15;
            int y = 80;
            int contador = 0;

            foreach (string btnText in buttons)
            {
                Button btn = new Button();
                btn.Text = btnText;
                btn.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                btn.Size = new Size(60, 60);
                btn.Location = new Point(x, y);

                // Asignar la función correcta según el botón
                if (btnText == "C")
                    btn.Click += new EventHandler(ButtonClear_Click);
                else if (btnText == "=")
                    btn.Click += new EventHandler(ButtonEquals_Click);
                else if (btnText == "+" || btnText == "-" || btnText == "*" || btnText == "/")
                    btn.Click += new EventHandler(Operator_Click);
                else
                    btn.Click += new EventHandler(Number_Click);

                this.Controls.Add(btn);

                // Mover coordenadas para el siguiente botón
                x += 65;
                contador++;
                if (contador % 4 == 0) // Cada 4 botones bajamos de fila
                {
                    x = 15;
                    y += 65;
                }
            }
        }

        // --- LÓGICA DE LA CALCULADORA ---

        // Cuando haces clic en un número (0-9)
        private void Number_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if ((display.Text == "0") || (isOperationPerformed))
                display.Clear();

            isOperationPerformed = false;
            display.Text += button.Text;
        }

        // Cuando haces clic en una operación (+ - * /)
        private void Operator_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            operationPerformed = button.Text;
            try
            {
                resultValue = Double.Parse(display.Text);
            }
            catch { }
            isOperationPerformed = true;
        }

        // Cuando haces clic en Borrar (C)
        private void ButtonClear_Click(object sender, EventArgs e)
        {
            display.Text = "0";
            resultValue = 0;
        }

        // Cuando haces clic en Igual (=)
        private void ButtonEquals_Click(object sender, EventArgs e)
        {
            switch (operationPerformed)
            {
                case "+":
                    display.Text = (resultValue + Double.Parse(display.Text)).ToString();
                    break;
                case "-":
                    display.Text = (resultValue - Double.Parse(display.Text)).ToString();
                    break;
                case "*":
                    display.Text = (resultValue * Double.Parse(display.Text)).ToString();
                    break;
                case "/":
                    if (Double.Parse(display.Text) != 0)
                        display.Text = (resultValue / Double.Parse(display.Text)).ToString();
                    else
                        display.Text = "Error";
                    break;
            }
            // Guardar resultado para seguir operando
            if (display.Text != "Error")
                resultValue = Double.Parse(display.Text);

            operationPerformed = "";
        }
    }
}