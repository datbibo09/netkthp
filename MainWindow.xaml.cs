using KTHP.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KTHP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        //tao dối tượng db context
        QlbanHangContext db = new QlbanHangContext();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            HienThiDuLieu();
            //Lấy dữ liệu cho combobox
            var queryCombo = from lsp in db.LoaiSanPhams
                             select lsp;
            cboLoai.ItemsSource = queryCombo.ToList();
            cboLoai.DisplayMemberPath = "TenLoai";//Hiển thị tên loại trong combo box
            cboLoai.SelectedValuePath = "MaLoai";//Khi chọn combo box trả về mã loại tương ứng
        }

        private void HienThiDuLieu()
        {
            var sanPhamQuery = from sp in db.SanPhams
                               orderby sp.DonGia descending

                               select new
                               {
                                   sp.MaSp,
                                   sp.TenSp,
                                   sp.MaLoaiNavigation.TenLoai,
                                   sp.DonGia,
                                   sp.SoLuong,
                                   ThanhTien = sp.DonGia * sp.SoLuong,
                               };
            dtgSanPham.ItemsSource = sanPhamQuery.ToList();
        }

        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            if (isCheck() == true)
            {
                //Tạo đối tượng sản phẩm mới
                SanPham spMoi = new SanPham();
                //gán các giá trị thuộc tính của đối tượng sản phẩm mới là giá trị user nhập
                spMoi.MaSp = txtMa.Text;
                spMoi.TenSp = txtTen.Text;
                spMoi.MaLoai = cboLoai.SelectedValue.ToString();
                spMoi.DonGia = int.Parse(txtDonGia.Text);
                spMoi.SoLuong = int.Parse(txtSoLuong.Text);
                //Thêm vào tập hợp các đối tượng sản phẩm của lớp thực thể sản phẩm
                db.SanPhams.Add(spMoi);
                //luu vao CSDL
                db.SaveChanges();
                //Hiển thi lai du lieu sau khi them
                HienThiDuLieu();

            }
        }
        private bool isCheck()
        {
            //Kiểm tra người dùng phải nhập tất cả trường dữ liệu
            if (txtMa.Text == "" || txtTen.Text == "" ||  txtDonGia.Text == "" || txtSoLuong.Text == "")
            {
                MessageBox.Show("Bạn phải nhập tất cả trường dữ liệu", "Thêm", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }

        private void btnSua_Click(object sender, RoutedEventArgs e)
        {
            //lấy sản phẩm muốn sửa là sản phẩm có mã nhập vào text box Mã sản phẩm
            var querySua = from sp in db.SanPhams
                           where sp.MaSp == txtMa.Text
                           select sp;
            SanPham spSua = querySua.FirstOrDefault();
            //neu co san pham co ma trung voi ma nhap vao text box Mã sản phẩm 
            if (spSua != null)
            {
                //suwae thông tin của sản phẩm tìm được, không sửa mã sản phẩm 
                if (isCheckDLSua() == true)
                {
                    spSua.TenSp = txtTen.Text;
                    spSua.MaLoai = cboLoai.SelectedValue.ToString();
                    spSua.SoLuong = int.Parse(txtSoLuong.Text);
                    spSua.DonGia = int.Parse(txtDonGia.Text);

                }
            }
            //LUU vao csdl
            db.SaveChanges();
            //hien thi lai du lieu sau khi sua
            HienThiDuLieu();
        }
        private bool isCheckDLSua()
        {
            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong < 0)
            {
                MessageBox.Show("Bạn phải nhập số lượng và số nguyên >0", "Sửa",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            if (!int.TryParse(txtDonGia.Text, out int donGia) || donGia < 0)
            {
                MessageBox.Show("Bạn phải nhập đơn giá và số nguyên >0", "Sửa",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;

            }
            return true;


        }

        private void btnXoa_Click(object sender, RoutedEventArgs e)
        {

            //lấy sản phẩm muốn xóa
            var queryXoa = from sp in db.SanPhams
                           where sp.MaSp == txtMa.Text
                           select sp;
            SanPham spXoa = queryXoa.FirstOrDefault();
            if (spXoa != null)//Nếu tìm thấy sản phẩm muốn xóa
            {
                //suwae thông tin của sản phẩm tìm được, không sửa mã sản phẩm 
               
                    //hiển thị thông báo xác nhận xóa
                    MessageBoxResult tl = MessageBox.Show("Bạn có muốn xóa sản phẩm này không?", "XÓA", MessageBoxButton.YesNo,
                        MessageBoxImage.Question);
                    if (tl == MessageBoxResult.Yes)//Nếu người dùng đồng ý muốn xóa
                    {
                        //xóa khỏi tập hợp đối tượng sản phẩm 
                        db.SanPhams.Remove(spXoa);
                        //LUU vao csdl
                        db.SaveChanges();
                        //hien thi lai du lieu sau khi sua
                        HienThiDuLieu();
                    }

                }
                else
                {
                    MessageBox.Show("Không có sản phẩm xuốn xóa", "XÓA", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }

        private void dtgSanPham_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dtgSanPham.SelectedItem != null)
            {
                var dongChon = (dynamic)dtgSanPham.SelectedItem;
                txtMa.Text = dongChon.MaSp;
                txtTen.Text = dongChon.TenSp;
                cboLoai.Text= dongChon.TenLoai;
                txtDonGia.Text=dongChon.DonGia.ToString();
                txtSoLuong.Text=dongChon.SoLuong.ToString();
            }
        }

        private void btnTim_Click(object sender, RoutedEventArgs e)
        {
            var queryTim = from sp in db.SanPhams
                           join lsp in db.LoaiSanPhams
                           on sp.MaLoai equals lsp.MaLoai//điều kiện kết nối 2 bảng
                           group sp by lsp.TenLoai into nhom//nhóm dữ liệu theo tên loại sản phẩm .Mỗi nhóm sẽ chứa sản phẩm cùng loại
                           select new
                           {
                            TenLoai=nhom.Key,
                            TongSoLuong=nhom.Sum(sp=>sp.SoLuong),
                            TongTien=nhom.Sum(sp=> sp.DonGia*sp.SoLuong)
                           };
            //Hiển thị sang cửa sổ khác
            Window1 myWindow = new Window1();
            myWindow.dtgTim.ItemsSource = queryTim.ToList();
            myWindow.ShowDialog();
        }
    }
    }
