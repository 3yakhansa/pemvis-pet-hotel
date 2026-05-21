Imports MySql.Data.MySqlClient

Public Class uc_DataUser

    Sub TampilData()

        Try

            OpenConnection()

            DA = New MySqlDataAdapter(
            "SELECT * FROM users",
            Conn)

            DT = New DataTable

            DA.Fill(DT)

            dgvUser.DataSource = DT

            ' =========================
            ' HEADER TEXT
            ' =========================
            dgvUser.Columns(0).HeaderText = "ID User"
            dgvUser.Columns(1).HeaderText = "Nama"
            dgvUser.Columns(2).HeaderText = "Username"
            dgvUser.Columns(3).HeaderText = "Password"
            dgvUser.Columns(4).HeaderText = "Role"

            ' =========================
            ' DESIGN DATAGRIDVIEW
            ' =========================
            With dgvUser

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
            ' PASSWORD MASKING
            ' =========================
            For Each row As DataGridViewRow In dgvUser.Rows

                Dim pw As String =
                row.Cells(3).Value.ToString()

                row.Cells(3).Value =
                New String("*", pw.Length)

            Next

            ' =========================
            ' ROLE COLOR
            ' =========================
            For Each row As DataGridViewRow In dgvUser.Rows

                Dim role As String =
                row.Cells(4).Value.ToString().ToLower()

                If role = "admin" Then

                    row.Cells(4).Style.ForeColor =
                    Color.SteelBlue

                    row.Cells(4).Style.Font =
                    New Font(
                        "Microsoft PhagsPa",
                        11,
                        FontStyle.Bold)

                ElseIf role = "staff" Then

                    row.Cells(4).Style.ForeColor =
                    Color.Green

                    row.Cells(4).Style.Font =
                    New Font(
                        "Microsoft PhagsPa",
                        11,
                        FontStyle.Bold)

                End If

            Next

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            CloseConnection()

        End Try

    End Sub

    Private Sub uc_DataUser_Load(sender As Object,
        e As EventArgs) Handles MyBase.Load

        TampilData()

    End Sub

    Private Sub btnTambah_Click(sender As Object,
        e As EventArgs) Handles btnTambah.Click

        Try

            OpenConnection()

            CMD = New MySqlCommand(
                "INSERT INTO users " &
                "(nama,username,password,role) " &
                "VALUES " &
                "(@nama,@username,@password,@role)", Conn)

            CMD.Parameters.AddWithValue("@nama", txtNama.Text)
            CMD.Parameters.AddWithValue("@username", txtUsername.Text)
            CMD.Parameters.AddWithValue("@password", txtPassword.Text)
            CMD.Parameters.AddWithValue("@role", cbRole.Text)

            CMD.ExecuteNonQuery()

            MessageBox.Show("Data berhasil ditambah")

            TampilData()

            Bersih()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            CloseConnection()

        End Try

    End Sub

    Private Sub btnEdit_Click(sender As Object,
        e As EventArgs) Handles btnEdit.Click

        Try

            OpenConnection()

            CMD = New MySqlCommand(
                "UPDATE users SET " &
                "nama=@nama, " &
                "username=@username, " &
                "password=@password, " &
                "role=@role " &
                "WHERE id_user=@id", Conn)

            CMD.Parameters.AddWithValue("@id", lblID.Text)
            CMD.Parameters.AddWithValue("@nama", txtNama.Text)
            CMD.Parameters.AddWithValue("@username", txtUsername.Text)
            CMD.Parameters.AddWithValue("@password", txtPassword.Text)
            CMD.Parameters.AddWithValue("@role", cbRole.Text)

            CMD.ExecuteNonQuery()

            MessageBox.Show("Data berhasil diubah")

            TampilData()

            Bersih()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            CloseConnection()

        End Try

    End Sub

    Private Sub btnHapus_Click(sender As Object,
        e As EventArgs) Handles btnHapus.Click

        Try

            OpenConnection()

            CMD = New MySqlCommand(
                "DELETE FROM users " &
                "WHERE id_user=@id", Conn)

            CMD.Parameters.AddWithValue("@id", lblID.Text)

            CMD.ExecuteNonQuery()

            MessageBox.Show("Data berhasil dihapus")

            TampilData()

            Bersih()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            CloseConnection()

        End Try

    End Sub

    Private Sub dgvUser_CellClick(sender As Object,
        e As DataGridViewCellEventArgs) _
        Handles dgvUser.CellClick

        If e.RowIndex >= 0 Then

            lblID.Text =
                dgvUser.Rows(e.RowIndex).Cells(0).Value.ToString()

            txtNama.Text =
                dgvUser.Rows(e.RowIndex).Cells(1).Value.ToString()

            txtUsername.Text =
                dgvUser.Rows(e.RowIndex).Cells(2).Value.ToString()

            txtPassword.Text =
                dgvUser.Rows(e.RowIndex).Cells(3).Value.ToString()

            cbRole.Text =
                dgvUser.Rows(e.RowIndex).Cells(4).Value.ToString()

        End If

    End Sub

    Sub Bersih()

        txtNama.Clear()
        txtUsername.Clear()
        txtPassword.Clear()

        cbRole.SelectedIndex = -1

        lblID.Text = ""

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub dgvUser_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUser.CellContentClick

    End Sub
End Class