using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjetoMVC.Data;
using ProjetoMVC.Models;

namespace ProjetoMVC.Controllers
{
    public class ProdutoController : Controller
    {
        private readonly AppDbContext _context;
        public ProdutoController(AppDbContext context)
        {
            _context = context;
        }
        /*
        public IActionResult Index()
        {
            return View(_context.Produtos.ToList());
        }
        */
        public async Task<IActionResult> Index()
        {
            var produtos = _context.Produtos.Include(p => p.Fornecedor);
            return View(await produtos.ToListAsync());
        }
        [HttpPost]
        public IActionResult Create(Produto produto)
        {
            
           _context.Produtos.Add(produto);
           _context.SaveChanges();
           return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["FornecedorId"] = new SelectList(
             _context.Fornecedores, "Id", "Nome");
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) 
                return NotFound();
            var produto = await _context.Produtos
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == id);
                if(produto == null) 
                    return NotFound();
                ViewData["FornecedorId"] = new SelectList(
                    await _context.Fornecedores.ToListAsync(),
                    "Id", "Nome", produto.FornecedorId);
                return View(produto);
        }
        /*public IActionResult Edit(int id)
        {
            var produto = _context.Produtos.Find(id);
            if(produto == null) return NotFound();
            return View(produto);
        }*/
        [HttpPost]
        [ValidateAntiForgeryToken]
        //public IActionResult Edit(Produto produto)
        public async Task<IActionResult> Edit(int id, Produto produto)
        {
            if (id != produto.Id) return NotFound();
            try
            {
                _context.Produtos.Update(produto);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Produtos.Any(e =>
                e.Id == produto.Id)) return NotFound();
                else throw;
            }
            ViewData["FornecedorId"] = new SelectList(
                    await _context.Fornecedores.ToListAsync(),
                    "Id", "Nome", produto.FornecedorId);
            return View();
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var produto = _context.Produtos.Find(id);
            if(produto == null) return NotFound();
            return View(produto);
        }
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var produto = _context.Produtos.Find(id);
            if (produto != null)
            {
                _context.Produtos.Remove(produto);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
