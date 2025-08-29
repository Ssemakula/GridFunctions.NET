namespace GridRoutines
{
    public static partial class GridGetItem
    {
        /// <summary>
        /// Get int value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static int GetIntRef(this DataGridView dgv, int _columnIndex) //Get integer value using column index
        {
            object cellValue;
            cellValue = GetValue(dgv, _columnIndex);
            if (cellValue == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(cellValue);
            }
        }

        /// <summary>
        /// Get int value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static int GetIntRef(this DataGridView dgv, string _columnIndex) //Get integer value using column name
        {
            object cellValue;
            cellValue = GetValue(dgv, _columnIndex);
            if (cellValue == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(cellValue);
            }
        }

        /// <summary>
        /// Get long value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static long GetLongRef(this DataGridView dgv, int _columnIndex) //Get integer value using column index
        {
            object cellValue;
            cellValue = GetValue(dgv, _columnIndex);
            if (cellValue == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt64(cellValue);
            }
        }

        /// <summary>
        /// Get long value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static long GetLongRef(this DataGridView dgv, string _columnIndex) //Get integer value using column name
        {
            object cellValue;
            cellValue = GetValue(dgv, _columnIndex);
            if (cellValue == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt64(cellValue);
            }
        }

        /// <summary>
        /// Get byte value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static byte GetByteRef(this DataGridView dgv, int _columnIndex) //Get integer value using column index
        {
            object cellValue;
            cellValue = GetValue(dgv, _columnIndex);
            if (cellValue == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToByte(cellValue);
            }
        }

        /// <summary>
        /// Get byte value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static byte GetByteRef(this DataGridView dgv, string _columnIndex) //Get integer value using column name
        {
            object cellValue;
            cellValue = GetValue(dgv, _columnIndex);
            if (cellValue == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToByte(cellValue);
            }
        }

        /// <summary>
        /// Get string value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static string GetStringRef(this DataGridView dgv, int _columnIndex) //Get string value using column index
        {
            object cellValue;
            cellValue = GetValue(dgv, _columnIndex);
            if (cellValue == null)
            {
                return "";
            }
            else
            {
                return cellValue.ToString();
            }
        }

        /// <summary>
        /// Get string value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static string GetStringRef(this DataGridView dgv, string _columnIndex) //Get string value using column name
        {
            object cellValue;
            cellValue = GetValue(dgv, _columnIndex);
            if (cellValue == null)
            {
                return "";
            }
            else
            {
                return cellValue.ToString();
            }
        }

        /// <summary>
        /// Get double value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static double GetDoubleRef(this DataGridView dgv, int _columnIndex) //Get double value using column index
        {
            object cellValue;
            cellValue = GetValue(dgv, _columnIndex);
            if (cellValue == null)
            {
                return 0D;
            }
            else
            {
                return Convert.ToDouble(cellValue);
            }
        }

        /// <summary>
        /// Get double value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static double GetDoubleRef(this DataGridView dgv, string _columnIndex) //Get double value using colum name
        {
            object cellValue;
            cellValue = GetValue(dgv, _columnIndex);
            if (cellValue == null)
            {
                return 0D;
            }
            else
            {
                return Convert.ToDouble(cellValue);
            }
        }

        /// <summary>
        /// Get decimal value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static decimal GetDecimalRef(this DataGridView dgv, string _columnIndex) //Get decimal value using column name
        {
            object cellValue;
            cellValue = GetValue(dgv, _columnIndex);
            if (cellValue == null)
            {
                return 0M;
            }
            else
            {
                return Convert.ToDecimal(cellValue);
            }
        }

        /// <summary>
        /// Get decimal value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static decimal GetDecimalRef(this DataGridView dgv, int _columnIndex) //Get decimal value using column index
        {
            object cellValue;
            cellValue = GetValue(dgv, _columnIndex);
            if (cellValue == null)
            {
                return 0M;
            }
            else
            {
                return Convert.ToDecimal(cellValue);
            }
        }

        /// <summary>
        /// Get value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static object GetValue(this DataGridView dgv, string _columnIndex) //Get value using column name
        {
            int rowIndex = 0; //int columnIndex = 0;
            int countMess = dgv.RowCount; //Check whether there are any records in dgv
            if (IsEmptyGrid(dgv))  //if none return null (alsways check if GetInRef() returns 0)
            {
                return null;
            }
            DataGridViewRow row = dgv.Rows[rowIndex];
            DataGridViewCell cell = row.Cells[_columnIndex];
            object? cellValue = cell.Value;
            if (dgv.SelectedRows.Count > 0) //have to select a full row...
            {
                int selectedRow = dgv.SelectedRows[0].Index; //Get the index of the first selected row
                object rowValue = GetCellValue(dgv, _columnIndex, selectedRow);
                cellValue = rowValue;
            }
            else if (dgv.SelectedCells.Count > 0) //Selected a cell
            {
                int selectedRow = dgv.SelectedCells[0].RowIndex; //Get the row index of the first selected cell
                object rowValue = GetCellValue(dgv, _columnIndex, selectedRow);
                cellValue = rowValue;
            }
            else
            {
                cellValue = null;
            }
            return cellValue;
        }

        /// <summary>
        /// Get value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnIndex"></param>
        /// <returns></returns>
        public static object GetValue(this DataGridView dgv, int _columnIndex) //Get value using column index
        {
            int rowIndex = 0; //int columnIndex = 0;
            int countMess = dgv.RowCount; //Check whether there are any records in dgv
            if (IsEmptyGrid(dgv))  //if none return 0 (alsways check if GetInRef() returns 0)
            {
                return null;
            }
            DataGridViewRow row = dgv.Rows[rowIndex];
            DataGridViewCell cell = row.Cells[_columnIndex];
            object? cellValue = cell.Value;
            if (dgv.SelectedRows.Count > 0) //have to select a full row...
            {
                DataGridViewRow selectedRow = dgv.SelectedRows[0];
                object? rowValue = selectedRow.Cells[_columnIndex].Value;
                cellValue = rowValue;
            }
            else if (dgv.SelectedCells.Count > 0) //Selected a cell
            {
                cell = dgv.SelectedCells[0];
                row = dgv.Rows[cell.RowIndex];
                cellValue = row.Cells[_columnIndex].Value;
            }
            else
            {
                cellValue = null;
            }
            return cellValue;
        }

        /// <summary>
        /// Get value from cell
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnName"></param>
        /// <param name="_rowIndex"></param>
        /// <returns></returns>
        public static object GetCellValue(this DataGridView dgv, string _columnName, int _rowIndex)
        {
            object? cellValue = dgv.Rows[_rowIndex].Cells[_columnName].Value;
            return cellValue;
        }

        /// <summary>
        /// Get decimal totals of a column
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnName"></param>
        /// <returns></returns>
        public static decimal GetDecimalColumnTotals(this DataGridView dgv, string _columnName)
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object? value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToDecimal(value);
                    }
                }
            }
            return total;
        }

        /// <summary>
        /// Get decimal totals of a column
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnName"></param>
        /// <returns></returns>
        public static decimal GetDecimalColumnTotals(this DataGridView dgv, int _columnName)
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object? value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToDecimal(value);
                    }
                }
            }
            return total;
        }

        /// <summary>
        /// Get double totals of a column
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnName"></param>
        /// <returns></returns>
        public static double GetDoubleColumnTotals(this DataGridView dgv, string _columnName)
        {
            double total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object? value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToDouble(value);
                    }
                }
            }
            return total;
        }

        /// <summary>
        /// Get double totals of a column
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnName"></param>
        /// <returns></returns>
        public static double GetDoubleColumnTotals(this DataGridView dgv, int _columnName)
        {
            double total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object? value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToDouble(value);
                    }
                }
            }
            return total;
        }

        /// <summary>
        /// Get int totals of a column
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnName"></param>
        /// <returns></returns>
        public static int GetIntColumnTotals(this DataGridView dgv, string _columnName)
        {
            int total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object? value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToInt32(value);
                    }
                }
            }
            return total;
        }

        /// <summary>
        /// Get int totals of a column
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnName"></param>
        /// <returns></returns>
        public static int GetIntColumnTotals(this DataGridView dgv, int _columnName)
        {
            int total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object? value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToInt32(value);
                    }
                }
            }
            return total;
        }

        /// <summary>
        /// Get long totals of a column
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnName"></param>
        /// <returns></returns>
        public static long GetLongColumnTotals(this DataGridView dgv, string _columnName)
        {
            long total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object? value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToInt64(value);
                    }
                }
            }
            return total;
        }

        /// <summary>
        /// Get long totals of a column
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="_columnName"></param>
        /// <returns></returns>
        public static long GetLongColumnTotals(this DataGridView dgv, int _columnName)
        {
            long total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object? value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToInt64(value);
                    }
                }
            }
            return total;
        }
    }
}