using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WMS.Data;
using WMS.Models;
using WMS.ViewModels;

namespace WMS.Controllers
{
    public class InboundDocumentsController : Controller
    {
        private readonly WMSContext _context;

        public InboundDocumentsController(WMSContext context)
        {
            _context = context;
        }

        // GET: InboundDocuments
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, List<string> documentNumbers, List<int> resourceIds, List<int> unitOfMeasureIds)
        {
            IQueryable<InboundDocument> inboundDocuments = _context.InboundDocuments.Include(i => i.InboundResources).ThenInclude(ir => ir.Resource).Include(i => i.InboundResources).ThenInclude(ir => ir.UnitOfMeasure);

            // Фильтрация по дате
            if (startDate.HasValue)
            {
                inboundDocuments = inboundDocuments.Where(d => d.DocumentDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                inboundDocuments = inboundDocuments.Where(d => d.DocumentDate <= endDate.Value);
            }

            // Фильтрация по номерам документов
            if (documentNumbers != null && documentNumbers.Any())
            {
                inboundDocuments = inboundDocuments.Where(d => documentNumbers.Contains(d.DocumentNumber));
            }

            // Фильтрация по ресурсам
            if (resourceIds != null && resourceIds.Any())
            {
                inboundDocuments = inboundDocuments.Where(d => d.InboundResources.Any(ir => resourceIds.Contains(ir.ResourceId)));
            }

            // Фильтрация по единицам измерения
            if (unitOfMeasureIds != null && unitOfMeasureIds.Any())
            {
                inboundDocuments = inboundDocuments.Where(d => d.InboundResources.Any(ir => unitOfMeasureIds.Contains(ir.UnitOfMeasureId)));
            }

            var viewModel = new InboundDocumentIndexViewModel
            {
                InboundDocuments = await inboundDocuments.ToListAsync(),
                StartDate = startDate,
                EndDate = endDate,
                DocumentNumbers = documentNumbers,
                ResourceIds = resourceIds,
                UnitOfMeasureIds = unitOfMeasureIds,
                Resources = new MultiSelectList(_context.Resources.ToList(), "Id", "Name", resourceIds),
                UnitsOfMeasure = new MultiSelectList(_context.UnitOfMeasures.ToList(), "Id", "Name", unitOfMeasureIds),
                DocumentNumberList = new MultiSelectList(_context.InboundDocuments.Select(i => i.DocumentNumber).Distinct().ToList(), null, null, documentNumbers)
            };

            return View(viewModel);
        }
        // GET: Warehouse
        public async Task<IActionResult> Warehouse()
        {
            var warehouseData = await _context.InboundResources
                .Include(ir => ir.Resource)
                .Include(ir => ir.UnitOfMeasure)
                .Include(ir => ir.InboundDocument)
                .Select(ir => new InboundResourceViewModel
                {
                    ResourceName = ir.Resource.Name,
                    UnitOfMeasureName = ir.UnitOfMeasure.Name,
                    Quantity = ir.Quantity,
                    DocumentNumber = ir.InboundDocument.DocumentNumber
                })
                .ToListAsync();

            return View(warehouseData);
        }
        // GET: InboundDocuments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inboundDocument = await _context.InboundDocuments
                .Include(i => i.InboundResources)
                .ThenInclude(ir => ir.Resource)
                .Include(i => i.InboundResources)
                .ThenInclude(ir => ir.UnitOfMeasure)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (inboundDocument == null)
            {
                return NotFound();
            }
            //Передаем viewbag для поиска ресурсов
            ViewBag.Resources = new SelectList(_context.Resources.Where(r => !r.IsArchived), "Id", "Name");
            ViewBag.UnitsOfMeasure = new SelectList(_context.UnitOfMeasures.Where(u => !u.IsArchived), "Id", "Name");
            return View(inboundDocument);
        }


        // GET: InboundDocuments/Create
        public IActionResult Create()
        {
            var viewModel = new InboundDocumentCreateViewModel
            {
                InboundDocument = new InboundDocument
                {
                    DocumentDate = DateTime.Now
                },
                Resources = _context.Resources.Where(r => !r.IsArchived)
                    .Select(r => new SelectListItem { Value = r.Id.ToString(), Text = r.Name }).ToList(),
                UnitsOfMeasure = _context.UnitOfMeasures.Where(u => !u.IsArchived)
                    .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Name }).ToList()
            };
            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InboundDocumentCreateViewModel viewModel)
        {
            // Проверка на уникальность имени
            if (_context.InboundDocuments.Any(d => d.DocumentNumber == viewModel.InboundDocument.DocumentNumber))
            {
                ModelState.AddModelError("InboundDocument.DocumentNumber", "Document number already exists.");
                return View(viewModel);
            }

            _context.Add(viewModel.InboundDocument);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: InboundDocuments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inboundDocument = await _context.InboundDocuments.FindAsync(id);
            if (inboundDocument == null)
            {
                return NotFound();
            }
            return View(inboundDocument);
        }

        // POST: InboundDocuments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DocumentNumber,DocumentDate")] InboundDocument inboundDocument)
        {
            if (id != inboundDocument.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inboundDocument);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InboundDocumentExists(inboundDocument.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(inboundDocument);
        }

        // GET: InboundDocuments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inboundDocument = await _context.InboundDocuments
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inboundDocument == null)
            {
                return NotFound();
            }

            return View(inboundDocument);
        }

        // POST: InboundDocuments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inboundDocument = await _context.InboundDocuments.FindAsync(id);
            _context.InboundDocuments.Remove(inboundDocument);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: InboundDocuments/AddResource/5
        [HttpGet]
        public async Task<IActionResult> AddResource(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inboundDocument = await _context.InboundDocuments.FindAsync(id);

            if (inboundDocument == null)
            {
                return NotFound();
            }

            ViewBag.Resources = new SelectList(_context.Resources.Where(r => !r.IsArchived), "Id", "Name");
            ViewBag.UnitsOfMeasure = new SelectList(_context.UnitOfMeasures.Where(u => !u.IsArchived), "Id", "Name");
            ViewBag.InboundDocumentId = id;  // Pass InboundDocumentId to the view

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddResource(int inboundDocumentId, int resourceId, int unitOfMeasureId, decimal quantity)
        {

            if (resourceId == 0 || unitOfMeasureId == 0 || quantity <= 0)
            {
                return BadRequest("Invalid input parameters.");
            }

            var inboundResource = new InboundResource
            {
                InboundDocumentId = inboundDocumentId,
                ResourceId = resourceId,
                UnitOfMeasureId = unitOfMeasureId,
                Quantity = quantity
            };

            _context.InboundResources.Add(inboundResource);
            await _context.SaveChangesAsync();

            await UpdateBalance(inboundResource); // Update the Balances table

            return RedirectToAction(nameof(Details), new { id = inboundDocumentId });
        }

        private bool InboundDocumentExists(int id)
        {
            return _context.InboundDocuments.Any(e => e.Id == id);
        }

        // GET: InboundDocuments/EditDocument/5
        public async Task<IActionResult> EditDocument(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inboundDocument = await _context.InboundDocuments
                .Include(i => i.InboundResources)
                    .ThenInclude(ir => ir.Resource)
                .Include(i => i.InboundResources)
                    .ThenInclude(ir => ir.UnitOfMeasure)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (inboundDocument == null)
            {
                return NotFound();
            }

            var viewModel = new InboundDocumentCreateViewModel
            {
                InboundDocument = inboundDocument,
                Resources = _context.Resources.Where(r => !r.IsArchived)
                    .Select(r => new SelectListItem { Value = r.Id.ToString(), Text = r.Name }).ToList(),
                UnitsOfMeasure = _context.UnitOfMeasures.Where(u => !u.IsArchived)
                    .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Name }).ToList()
            };

            //Предварительно выбираем ресурс
            if (inboundDocument.InboundResources != null && inboundDocument.InboundResources.Any())
            {
                var firstResource = inboundDocument.InboundResources.First();
                viewModel.ResourceId = firstResource.ResourceId;
                viewModel.UnitOfMeasureId = firstResource.UnitOfMeasureId;
                viewModel.Quantity = firstResource.Quantity;
            }

            return View("InboundDocumentEdit", viewModel);
        }

        // POST: InboundDocuments/EditDocument/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDocument(int id, InboundDocumentCreateViewModel viewModel)
        {
            if (id != viewModel.InboundDocument.Id)
            {
                return NotFound(); // ID не совпадают, ошибка
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // 1. Получаем существующий документ
                    var inboundDocument = await _context.InboundDocuments
                        .Include(i => i.InboundResources)
                        .FirstOrDefaultAsync(i => i.Id == id);

                    if (inboundDocument == null)
                    {
                        return NotFound();
                    }

                    // 2. Обновляем основные свойства
                    inboundDocument.DocumentNumber = viewModel.InboundDocument.DocumentNumber;
                    inboundDocument.DocumentDate = viewModel.InboundDocument.DocumentDate;

                    //3. Получаем старые данные о ресурсах
                    var oldResource = inboundDocument.InboundResources.FirstOrDefault();

                    // 4. Удаляем существующие ресурсы
                    _context.InboundResources.RemoveRange(inboundDocument.InboundResources);

                    // 5. Создаем и добавляем новый ресурс
                    var inboundResource = new InboundResource
                    {
                        ResourceId = viewModel.ResourceId,
                        UnitOfMeasureId = viewModel.UnitOfMeasureId,
                        Quantity = viewModel.Quantity,
                        InboundDocumentId = inboundDocument.Id
                    };
                    inboundDocument.InboundResources = new List<InboundResource> { inboundResource };

                    // 6. Обновляем баланс (отмена старого и добавление нового)
                    await UpdateBalance(inboundResource, oldResource); // Проходят как новые, так и старые

                    // 7. Сохраняем изменения
                    _context.Update(inboundDocument);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Details), new { id = inboundDocument.Id });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InboundDocumentExists(viewModel.InboundDocument.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            // Если ModelState невалиден, возвращаем представление с ошибками
            viewModel.Resources = _context.Resources.Where(r => !r.IsArchived)
               .Select(r => new SelectListItem { Value = r.Id.ToString(), Text = r.Name }).ToList();
            viewModel.UnitsOfMeasure = _context.UnitOfMeasures.Where(u => !u.IsArchived)
                .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Name }).ToList();
            return View("InboundDocumentEdit", viewModel);
        }

        private async Task UpdateBalance(InboundResource newResource, InboundResource oldResource = null)
        {
            if (oldResource != null)
            {
                var oldBalance = await _context.Balances.FirstOrDefaultAsync(b => b.ResourceId == oldResource.ResourceId && b.UnitOfMeasureId == oldResource.UnitOfMeasureId);
                if (oldBalance != null)
                {
                    oldBalance.Quantity -= oldResource.Quantity;
                }
            }

            if (newResource != null)
            {
                var balance = await _context.Balances.FirstOrDefaultAsync(b => b.ResourceId == newResource.ResourceId && b.UnitOfMeasureId == newResource.UnitOfMeasureId);

                if (balance == null)
                {
                    balance = new Balance()
                    {
                        Quantity = newResource.Quantity,
                        ResourceId = newResource.ResourceId,
                        UnitOfMeasureId = newResource.UnitOfMeasureId
                    };
                    _context.Balances.Add(balance);
                }
                else
                {
                    balance.Quantity += newResource.Quantity;
                }
            }
            await _context.SaveChangesAsync();
        }
        // GET: InboundDocuments/Cancel/5
        public async Task<IActionResult> Cancel(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inboundDocument = await _context.InboundDocuments
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inboundDocument == null)
            {
                return NotFound();
            }

            return View(inboundDocument);
        }

        // POST: InboundDocuments/Cancel/5
        [HttpPost, ActionName("Cancel")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelConfirmed(int id)
        {
            var inboundDocument = await _context.InboundDocuments
                .Include(i => i.InboundResources)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (inboundDocument == null)
            {
                return NotFound();
            }

            // Обратное вливание на баланс для удаления ВСЕХ ресурсов в документе
            foreach (var resource in inboundDocument.InboundResources)
            {
                await UpdateBalance(null, resource); 
            }

            inboundDocument.IsCancelled = true;
            _context.Update(inboundDocument);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Balance() // Переименовано действие
        {
            var balanceData = await _context.Balances
                .Include(b => b.Resource)
                .Include(b => b.UnitOfMeasure)
                .ToListAsync();

            // Создание экземпляров BalanceViewModel из данных баланса
            var balanceViewModels = balanceData.Select(b => new BalanceViewModel
            {
                ResourceName = b.Resource.Name,
                UnitOfMeasureName = b.UnitOfMeasure.Name,
                Quantity = b.Quantity,
            }).ToList();

            return View(balanceViewModels); // Возвращаем представление Balance.cshtml
        }
    }
}