using Microsoft.AspNetCore.Mvc;
using NgoGiaHuy_BT5.Repository;
using System.Linq;

namespace NgoGiaHuy_BT5.Controllers
{
    // KHÔNG CÓ thẻ [Area("Admin")] và KHÔNG CÓ [Authorize] -> Ai cũng truy cập được
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository; // Bổ sung thêm repository này

        // Khai báo tiêm cả 2 repository vào Constructor
        public ProductController(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        // LẤY DANH SÁCH SẢN PHẨM PHÍA KHÁCH HÀNG (Đã ráp code bộ lọc danh mục của bạn)
        public async Task<IActionResult> Index(int? categoryId)
        {
            var products = await _productRepository.GetAllAsync();

            // Nếu khách hàng chọn một danh mục cụ thể, tiến hành lọc dữ liệu
            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value).ToList();
            }

            // Truyền danh mục hiện tại đang chọn sang View để làm hiệu ứng Active nút bấm
            ViewBag.CurrentCategoryId = categoryId;

            // Lấy lại toàn bộ danh mục để hiển thị thanh menu lọc trên giao diện
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.CategoriesList = categories;

            return View(products);
        }

        // Khách hàng, Member vào xem chi tiết một sản phẩm
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}