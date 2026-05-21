Imports MySql.Data.MySqlClient

Public Class uc_DataOwner

    Sub TampilData()

        Try

            OpenConnection()

            DA = New MySqlDataAdapter(
            "SELECT * FROM `owner`",
            Conn)

            DT = New DataTable

            DA.Fill(DT)

            dgvOwner.DataSource = DT

            ' =========================
            ' HEADER TEXT
            ' =========================
            dgvOwner.Columns(0).HeaderText = "ID Owner"
            dgvOwner.Columns(1).HeaderText = "Nama Owner"
            dgvOwner.Columns(2).HeaderText = "No HP"
            dgvOwner.Columns(3).HeaderText = "Alamat"
            dgvOwner.Columns(4).HeaderText = "Email"

            ' =========================
            ' DESIGN DATAGRIDVIEW
            ' =========================
            With dgvOwner

                .AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill

                .BackgroundColor = Color.White

                .BorderStyle = BorderStyle.None

                .AllowUserToAddRows = False

                .AllowUserToDeleteRows = False

                .ReadOnly = True

                .RowHeadersVisible = False

                .SelectionMode =
                DataGridViewSelectionMode.FullRowSelect

                .MultiSelect = False

                .EnableHeadersVisualStyles = False

                ' =========================
                ' FONT
                ' =========================
                .DefaultCellStyle.Font =
                New Font("Microsoft PhagsPa", 11)

                .ColumnHeadersDefaultCellStyle.Font =
                New Font(
                    "Microsoft PhagsPa",
                    11,
                    FontStyle.Bold)

                ' =========================
                ' HEADER STYLE
                ' =========================
                .ColumnHeadersDefaultCellStyle.BackColor =
                Color.SteelBlue

                .ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White

                .ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter

                .ColumnHeadersHeight = 45

                ' =========================
                ' CELL STYLE
                ' =========================
                .DefaultCellStyle.SelectionBackColor =
                Color.LightSteelBlue

                .DefaultCellStyle.SelectionForeColor =
                Color.Black

                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter

                .RowsDefaultCellStyle.BackColor =
                Color.White

                .AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 245, 245)

                .RowTemplate.Height = 40

                .GridColor = Color.Gainsboro

            End With

            ' =========================
            ' ALIGNMENT KHUSUS
            ' =========================
            dgvOwner.Columns(1).DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleLeft

            dgvOwner.Columns(3).DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleLeft

            dgvOwner.Columns(4).DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleLeft

            ' =========================
            ' WARNA EMAIL
            ' =========================
            For Each row As DataGridViewRow In dgvOwner.Rows

                row.Cells(4).Style.ForeColor =
                Color.SteelBlue

            Next

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            CloseConnection()

        End Try

    End Sub

    Private Sub uc_DataOwner_Load(sender As Object,
        e As EventArgs) Handles MyBase.Load

        TampilData()

    End Sub

    Private Sub btnTambah_Click(sender As Object,
        e As EventArgs) Handles btnTambah.Click

        Try

            OpenConnection

            CMD = New MySqlCommand(
                "INSERT INTO owner
                (nama_owner,no_hp,alamat,email)
                VALUES
                (@nama,@hp,@alamat,@email)", Conn)

            CMD.Parameters.AddWithValue("@nama", txtNama.Text)
            CMD.Parameters.AddWithValue("@hp", txtNoHP.Text)
            CMD.Parameters.AddWithValue("@alamat", txtAlamat.Text)
            CMD.Parameters.AddWithValue("@email", txtEmail.Text)

            CMD.ExecuteNonQuery

            MessageBox.Show("Data berhasil ditambah")

            TampilData

            Bersih

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            CloseConnection

        End Try

    End Sub

    Private Sub btnEdit_Click(sender As Object,
        e As EventArgs) Handles btnEdit.Click

        Try

            OpenConnection

            CMD = New MySqlCommand(
                "UPDATE owner SET
                nama_owner=@nama,
                no_hp=@hp,
                alamat=@alamat,
                email=@email
                WHERE id_owner=@id", Conn)

            CMD.Parameters.AddWithValue("@id", txtID.Text)
            CMD.Parameters.AddWithValue("@nama", txtNama.Text)
            CMD.Parameters.AddWithValue("@hp", txtNoHP.Text)
            CMD.Parameters.AddWithValue("@alamat", txtAlamat.Text)
            CMD.Parameters.AddWithValue("@email", txtEmail.Text)

            CMD.ExecuteNonQuery

            MessageBox.Show("Data berhasil diubah")

            TampilData

            Bersih

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            CloseConnection

        End Try

    End Sub

    Private Sub btnHapus_Click(sender As Object,
        e As EventArgs) Handles btnHapus.Click

        Try

            OpenConnection

            CMD = New MySqlCommand(
                "DELETE FROM owner
                WHERE id_owner=@id", Conn)

            CMD.Parameters.AddWithValue("@id", txtID.Text)

            CMD.ExecuteNonQuery

            MessageBox.Show("Data berhasil dihapus")

            TampilData

            Bersih

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            CloseConnection

        End Try

    End Sub

    Private Sub dgvOwner_CellClick(sender As Object,
        e As DataGridViewCellEventArgs) _
        Handles dgvOwner.CellClick

        If e.RowIndex >= 0 Then

            txtID.Text =
                dgvOwner.Rows(e.RowIndex).Cells(0).Value.ToString()

            txtNama.Text =
                dgvOwner.Rows(e.RowIndex).Cells(1).Value.ToString()

            txtNoHP.Text =
                dgvOwner.Rows(e.RowIndex).Cells(2).Value.ToString()

            txtAlamat.Text =
                dgvOwner.Rows(e.RowIndex).Cells(3).Value.ToString()

            txtEmail.Text =
                dgvOwner.Rows(e.RowIndex).Cells(4).Value.ToString()

        End If

    End Sub

    Sub Bersih()

        txtNama.Clear()
        txtNoHP.Clear()
        txtAlamat.Clear()
        txtEmail.Clear()

        txtID.Text = ""

    End Sub

    Private Sub dgvOwner_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvOwner.CellContentClick

    End Sub

    Private Sub txtAlamat_TextChanged(sender As Object, e As EventArgs) Handles txtAlamat.TextChanged

    End Sub
End Class