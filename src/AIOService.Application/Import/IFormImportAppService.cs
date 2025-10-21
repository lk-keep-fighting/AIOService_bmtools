using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService
{
   public interface IFormImportAppService
    {
        string FormDataImport(FormImportInputDto input);
    }
}
