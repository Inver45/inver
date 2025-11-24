namespace WindowsFormsApp9
{
    partial class Form3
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
            this.materialtypeimportBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.material_type_importTableAdapter = new WindowsFormsApp9.MsterFloorDataSetTableAdapters.Material_type_importTableAdapter();
            this.кодDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.типМатериалаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.процентБракаМатериалаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.msterFloorDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.materialtypeimportBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.кодDataGridViewTextBoxColumn,
            this.типМатериалаDataGridViewTextBoxColumn,
            this.процентБракаМатериалаDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.materialtypeimportBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(233, 130);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(240, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // msterFloorDataSet
            // 
            this.msterFloorDataSet.DataSetName = "MsterFloorDataSet";
            this.msterFloorDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // materialtypeimportBindingSource
            // 
            this.materialtypeimportBindingSource.DataMember = "Material_type_import";
            this.materialtypeimportBindingSource.DataSource = this.msterFloorDataSet;
            // 
            // material_type_importTableAdapter
            // 
            this.material_type_importTableAdapter.ClearBeforeFill = true;
            // 
            // кодDataGridViewTextBoxColumn
            // 
            this.кодDataGridViewTextBoxColumn.DataPropertyName = "Код";
            this.кодDataGridViewTextBoxColumn.HeaderText = "Код";
            this.кодDataGridViewTextBoxColumn.Name = "кодDataGridViewTextBoxColumn";
            // 
            // типМатериалаDataGridViewTextBoxColumn
            // 
            this.типМатериалаDataGridViewTextBoxColumn.DataPropertyName = "Тип материала";
            this.типМатериалаDataGridViewTextBoxColumn.HeaderText = "Тип материала";
            this.типМатериалаDataGridViewTextBoxColumn.Name = "типМатериалаDataGridViewTextBoxColumn";
            // 
            // процентБракаМатериалаDataGridViewTextBoxColumn
            // 
            this.процентБракаМатериалаDataGridViewTextBoxColumn.DataPropertyName = "Процент брака материала";
            this.процентБракаМатериалаDataGridViewTextBoxColumn.HeaderText = "Процент брака материала";
            this.процентБракаМатериалаDataGridViewTextBoxColumn.Name = "процентБракаМатериалаDataGridViewTextBoxColumn";
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.msterFloorDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.materialtypeimportBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private MsterFloorDataSet msterFloorDataSet;
        private System.Windows.Forms.BindingSource materialtypeimportBindingSource;
        private MsterFloorDataSetTableAdapters.Material_type_importTableAdapter material_type_importTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn кодDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn типМатериалаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn процентБракаМатериалаDataGridViewTextBoxColumn;
    }
}