namespace WindowsFormsApp9
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.msterFloorDataSet = new WindowsFormsApp9.MsterFloorDataSet();
            this.productsimportBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.products_importTableAdapter = new WindowsFormsApp9.MsterFloorDataSetTableAdapters.Products_importTableAdapter();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.типПродукцииDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.наименованиеПродукцииDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.артикулDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.минимальнаяСтоимостьДляПартнераDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.msterFloorDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsimportBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // msterFloorDataSet
            // 
            this.msterFloorDataSet.DataSetName = "MsterFloorDataSet";
            this.msterFloorDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // productsimportBindingSource
            // 
            this.productsimportBindingSource.DataMember = "Products_import";
            this.productsimportBindingSource.DataSource = this.msterFloorDataSet;
            // 
            // products_importTableAdapter
            // 
            this.products_importTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.типПродукцииDataGridViewTextBoxColumn,
            this.наименованиеПродукцииDataGridViewTextBoxColumn,
            this.артикулDataGridViewTextBoxColumn,
            this.минимальнаяСтоимостьДляПартнераDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.productsimportBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(285, 131);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(240, 150);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // типПродукцииDataGridViewTextBoxColumn
            // 
            this.типПродукцииDataGridViewTextBoxColumn.DataPropertyName = "Тип продукции";
            this.типПродукцииDataGridViewTextBoxColumn.HeaderText = "Тип продукции";
            this.типПродукцииDataGridViewTextBoxColumn.Name = "типПродукцииDataGridViewTextBoxColumn";
            // 
            // наименованиеПродукцииDataGridViewTextBoxColumn
            // 
            this.наименованиеПродукцииDataGridViewTextBoxColumn.DataPropertyName = "Наименование продукции";
            this.наименованиеПродукцииDataGridViewTextBoxColumn.HeaderText = "Наименование продукции";
            this.наименованиеПродукцииDataGridViewTextBoxColumn.Name = "наименованиеПродукцииDataGridViewTextBoxColumn";
            // 
            // артикулDataGridViewTextBoxColumn
            // 
            this.артикулDataGridViewTextBoxColumn.DataPropertyName = "Артикул";
            this.артикулDataGridViewTextBoxColumn.HeaderText = "Артикул";
            this.артикулDataGridViewTextBoxColumn.Name = "артикулDataGridViewTextBoxColumn";
            // 
            // минимальнаяСтоимостьДляПартнераDataGridViewTextBoxColumn
            // 
            this.минимальнаяСтоимостьДляПартнераDataGridViewTextBoxColumn.DataPropertyName = "Минимальная стоимость для партнера";
            this.минимальнаяСтоимостьДляПартнераDataGridViewTextBoxColumn.HeaderText = "Минимальная стоимость для партнера";
            this.минимальнаяСтоимостьДляПартнераDataGridViewTextBoxColumn.Name = "минимальнаяСтоимостьДляПартнераDataGridViewTextBoxColumn";
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form4";
            this.Text = "Form4";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.msterFloorDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsimportBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private MsterFloorDataSet msterFloorDataSet;
        private System.Windows.Forms.BindingSource productsimportBindingSource;
        private MsterFloorDataSetTableAdapters.Products_importTableAdapter products_importTableAdapter;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn типПродукцииDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn наименованиеПродукцииDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn артикулDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn минимальнаяСтоимостьДляПартнераDataGridViewTextBoxColumn;
    }
}