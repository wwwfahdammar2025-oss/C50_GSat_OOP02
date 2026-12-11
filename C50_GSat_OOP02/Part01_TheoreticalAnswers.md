# OOP 02 - Part 01: Theoretical Answers (الإجابات النظرية)

## Question 1

**a) What is the difference between a class and a struct?**

الفرق الأساسي: الـ `class` من نوع **Reference Type** (نوع مرجعي)، والـ `struct` من نوع **Value Type** (نوع قيمي). ومن هذا الفرق تنتج باقي الاختلافات:

| وجه المقارنة | `class` | `struct` |
|---|---|---|
| النوع | Reference Type | Value Type |
| التخزين | الكائن يُخزَّن في الـ heap، والمتغير يحمل **مرجعًا** (reference) إليه | البيانات تُخزَّن مباشرة داخل المتغير (مثلًا على الـ stack للمتغير المحلي) |
| النسخ | يُنسخ **المرجع** فقط، فيشير المتغيران إلى نفس الكائن | تُنسخ **كل القيم**، فيكون لكل متغير بياناته الخاصة |
| القيمة الافتراضية | `null` | كل الحقول بقيمها الافتراضية (لا يكون `null` أبدًا) |
| الوراثة | يمكن أن يرث من class آخر، ويمكن أن يكون أبًا لغيره | لا يرث من struct أو class آخر، ولا يمكن أن يكون أبًا (لكن يمكنه تنفيذ interfaces) |
| الاستخدام المناسب | كائنات لها سلوك وهوية مثل `Shipment` | قيم صغيرة وبسيطة مثل `DeliveryAddress` |

مثال يوضح الفرق في النسخ:

```csharp
DeliveryAddress a1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
DeliveryAddress a2 = a1;            // struct: a2 is a separate copy
a2.BuildingNumber = 20;             // a1.BuildingNumber is still 15

Shipment s1 = new Shipment("SH001");
Shipment s2 = s1;                   // class: s2 points to the same object
s2.Description = "Laptop";          // s1.Description is "Laptop" too
```

- مع الـ `struct`: تعديل النسخة `a2` **لا يغيّر** الأصل `a1`.
- مع الـ `class`: `s1` و`s2` يشيران إلى **نفس الكائن**، فتعديل أحدهما يظهر في الآخر.

**b) Why are classes more suitable than structs for large applications?**

1. **الوراثة وتعدد الأشكال (Inheritance & Polymorphism):** تستطيع الـ classes مشاركة الكود عبر class أب، وتغيير السلوك بـ `override`. مثلًا: `StandardShipment` و`ExpressShipment` و`InternationalShipment` كلها ترث من `Shipment`. الـ struct لا يستطيع ذلك.
2. **مشاركة نفس الكائن:** يمكن لعدة أجزاء من البرنامج استخدام كائن واحد، وأي تعديل يظهر للجميع. أما مع الـ struct فكل إسناد أو استدعاء method يعمل على **نسخة**، فقد تضيع التعديلات. في Assignment 01 كان `center[0]` يُرجع **نسخة** من الشحنة وليس الشحنة المخزّنة داخل الـ center.
3. **لا تكلفة نسخ كبيرة:** الـ struct الكبير يُنسخ بالكامل في كل إسناد أو تمريره لـ method، بينما الـ class يُنسخ منه المرجع الصغير فقط.
4. **حالة "لا يوجد قيمة" بشكل طبيعي:** متغير الـ class يمكن أن يكون `null` عندما لا يوجد كائن. أما الـ struct فله قيمة دائمًا، ولذلك اضطررنا في Assignment 01 إلى استخدام `default(Shipment)` وفحص كود التتبع الفارغ لمعرفة هل الخانة فارغة.
5. **سهولة التوسع:** يمكن إضافة حقول وmethods وأنواع مشتقة جديدة للـ class دون تغيير الكود الذي يستخدمه.

**الخلاصة:** يبقى الـ struct مناسبًا للبيانات الصغيرة البسيطة التي تشبه القيم، ولهذا يبقى `DeliveryAddress` من نوع struct.

---

## Question 2

```csharp
public class Shipment
{
    public string TrackingCode { get; set; }
}

public class ExpressShipment : Shipment
{
    public decimal ExtraFee { get; set; }
}
```

**a) Which class is the parent class?**

الـ class الأب (Parent / Base class) هو `Shipment`. العبارة `: Shipment` في تعريف `ExpressShipment` توضح أنه يرث منه.

**b) Which class is the child class?**

الـ class الابن (Child / Derived class) هو `ExpressShipment`.

**c) What members are inherited by ExpressShipment?**

يرث `ExpressShipment` الخاصية العامة `TrackingCode` من `Shipment`، فيستطيع استخدامها دون إعادة تعريفها. أما `ExtraFee` فليست موروثة لأنها تخص `ExpressShipment` وحده.

```csharp
ExpressShipment express = new ExpressShipment();
express.TrackingCode = "SH002";   // inherited from Shipment
express.ExtraFee = 30;            // declared in ExpressShipment
```

ملاحظات: الـ constructors **لا تُورَّث**، والأعضاء `private` في الأب لا يستطيع الابن الوصول إليها مباشرة.

**d) Why is inheritance better than duplicating the same code in multiple classes?**

1. **إعادة استخدام الكود:** الأعضاء المشتركة تُكتب مرة واحدة في الـ class الأب بدل تكرارها في كل class ابن.
2. **سهولة الصيانة:** أي إصلاح أو تعديل يتم في مكان واحد ويظهر في كل الأبناء. مثلًا قواعد الـ validation في `Shipment` تنطبق على `StandardShipment` و`ExpressShipment` و`InternationalShipment`.
3. **أخطاء أقل:** الكود المكرر قد يصبح غير متناسق عند تعديل نسخة ونسيان الباقي.
4. **تعدد الأشكال (Polymorphism):** يمكن تخزين كل أنواع الشحنات في مصفوفة واحدة `Shipment[]`، ولكل نوع أن يغيّر السلوك بـ `override` مثل `EstimatedCost`.
5. **سهولة التوسع:** يمكن إضافة نوع شحنة جديد بالوراثة من `Shipment` دون تعديل الـ classes الموجودة.
