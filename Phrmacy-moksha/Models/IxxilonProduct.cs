namespace PhrmacyV2.Models
{
    public class IxxilonProduct
    {
        public int Id { get; set; } // رقم PZN
        public string Text1 { get; set; } = string.Empty; // الوصف الكامل للمنتج
        public string Text2 { get; set; } = string.Empty; // المعلومات الإلزامية للأدوية
        public string Text3 { get; set; } = string.Empty; // قائمة المكونات (مكملات غذائية)
        public string Text4 { get; set; } = string.Empty; // المكونات حسب INCI (مستحضرات تجميل)

        // روابط الصور - 8 أنواع مختلفة من الصور
        public string Image1 { get; set; } = string.Empty; // صورة أمامية
        public string Image2 { get; set; } = string.Empty; // صورة جانبية يسار
        public string Image3 { get; set; } = string.Empty; // صورة جانبية يمين
        public string Image4 { get; set; } = string.Empty; // صورة مائلة يسار
        public string Image5 { get; set; } = string.Empty; // صورة مائلة يمين
        public string Image6 { get; set; } = string.Empty; // صور أخرى (بليستر)
        public string Image7 { get; set; } = string.Empty; // محجوز للمستقبل
        public string Image8 { get; set; } = string.Empty; // صورة عامة

        // روابط ملفات PDF - 8 أنواع مختلفة
        public string Pdf1 { get; set; } = string.Empty; // بيانات LMIV
        public string Pdf2 { get; set; } = string.Empty; // نشرة المريض
        public string Pdf3 { get; set; } = string.Empty; // ملفات PDF أخرى
        public string Pdf4 { get; set; } = string.Empty; // تعليمات الاستخدام
        public string Pdf5 { get; set; } = string.Empty; // كتيبات
        public string Pdf6 { get; set; } = string.Empty; // صحائف بيانات السلامة
        public string Pdf7 { get; set; } = string.Empty; // تعليمات اليد الزرقاء
        public string Pdf8 { get; set; } = string.Empty; // تعليمات اليد الحمراء
    }

    // كائن الاستجابة من API عند طلب قائمة المنتجات
    public class IxxilonApiResponse
    {
        public List<IxxilonProductData> Data { get; set; } = new(); // قائمة المنتجات
        public IxxilonMeta Meta { get; set; } = new(); // معلومات عن البيانات
        public IxxilonLinks Links { get; set; } = new(); // روابط التنقل بين الصفحات
    }

    // كائن يمثل بيانات المنتج في القائمة
    public class IxxilonProductData
    {
        public string Id { get; set; } = string.Empty; // رابط API للمنتج (مثل "/api/products/123456")
        public string Type { get; set; } = string.Empty; // نوع البيانات (دائماً "Product")
        public IxxilonProductAttributes Attributes { get; set; } = new(); // السمات
    }

    // سمات المنتج في القائمة
    public class IxxilonProductAttributes
    {
        public int _id { get; set; } // رقم PZN
    }

    // معلومات عن البيانات المسترجعة
    public class IxxilonMeta
    {
        public int TotalItems { get; set; } // إجمالي عدد المنتجات
        public int ItemsPerPage { get; set; } // عدد المنتجات في كل صفحة
        public int CurrentPage { get; set; } // الصفحة الحالية
    }

    // روابط التنقل بين الصفحات
    public class IxxilonLinks
    {
        public string Self { get; set; } = string.Empty; // رابط الصفحة الحالية
        public string First { get; set; } = string.Empty; // رابط الصفحة الأولى
        public string Last { get; set; } = string.Empty; // رابط الصفحة الأخيرة
        public string Next { get; set; } = string.Empty; // رابط الصفحة التالية
        public string Prev { get; set; } = string.Empty; // رابط الصفحة السابقة
    }
}
