namespace WindowsFormsApp9
{
    partial class Form2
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.msterFloorDataSet = new WindowsFormsApp9.MsterFloorDataSet();
            this.partnerproductsimportBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.partner_products_importTableAdapter = new WindowsFormsApp9.MsterFloorDataSetTableAdapters.Partner_products_importTableAdapter();
            this.продукцияDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.наименованиеПартнераDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.количествоПродукцииDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.датаПродажиDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.msterFloorDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.partnerproductsimportBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.продукцияDataGridViewTextBoxColumn,
            this.наименованиеПартнераDataGridViewTextBoxColumn,
            this.количествоПродукцииDataGridViewTextBoxColumn,
            this.датаПродажиDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.partnerproductsimportBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(183, 75);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(498, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // msterFloorDataSet
            // 
            this.msterFloorDataSet.DataSetName = "MsterFloorDataSet";
            this.msterFloorDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // partnerproductsimportBindingSource
            // 
            this.partnerproductsimportBindingSource.DataMember = "Partner_products_import";
            this.partnerproductsimportBindingSource.DataSource = this.msterFloorDataSet;
            // 
            // partner_products_importTableAdapter
            // 
            this.partner_products_importTableAdapter.ClearBeforeFill = true;
            // 
            // продукцияDataGridViewTextBoxColumn
            // 
            this.продукцияDataGridViewTextBoxColumn.DataPropertyName = "Продукция";
            this.продукцияDataGridViewTextBoxColumn.HeaderText = "Продукция";
            this.продукцияDataGridViewTextBoxColumn.Name = "продукцияDataGridViewTextBoxColumn";
            // 
            // наименованиеПартнераDataGridViewTextBoxColumn
            // 
            this.наименованиеПартнераDataGridViewTextBoxColumn.DataPropertyName = "Наименование партнера";
            this.наименованиеПартнераDataGridViewTextBoxColumn.HeaderText = "Наименование партнера";
            this.наименованиеПартнераDataGridViewTextBoxColumn.Name = "наименованиеПартнераDataGridViewTextBoxColumn";
            // 
            // количествоПродукцииDataGridViewTextBoxColumn
            // 
            this.количествоПродукцииDataGridViewTextBoxColumn.DataPropertyName = "Количество продукции";
            this.количествоПродукцииDataGridViewTextBoxColumn.HeaderText = "Количество продукции";
            this.количествоПродукцииDataGridViewTextBoxColumn.Name = "количествоПродукцииDataGridViewTextBoxColumn";
            // 
            // датаПродажиDataGridViewTextBoxColumn
            // 
            this.датаПродажиDataGridViewTextBoxColumn.DataPropertyName = "Дата продажи";
            this.датаПродажиDataGridViewTextBoxColumn.HeaderText = "Дата продажи";
            this.датаПродажиDataGridViewTextBoxColumn.Name = "датаПродажиDataGridViewTextBoxColumn";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.msterFloorDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.partnerproductsimportBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private MsterFloorDataSet msterFloorDataSet;
        private System.Windows.Forms.BindingSource partnerproductsimportBindingSource;
        private MsterFloorDataSetTableAdapters.Partner_products_importTableAdapter partner_products_importTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn продукцияDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn наименованиеПартнераDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn количествоПродукцииDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn датаПродажиDataGridViewTextBoxColumn;
    }
}