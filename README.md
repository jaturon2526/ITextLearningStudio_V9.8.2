# iText Core 9.8.2 Learning Studio (.NET 10)

เว็บแอปพลิเคชันสำหรับเรียนรู้และฝึกปฏิบัติ **iText Core 9.8.2 (C# / .NET 10 — Open Source / AGPL Free Version)** แบบโต้ตอบได้ รันง่ายในคำสั่งเดียวเหมือน Live Server

## ฟีเจอร์หลัก
- **59 บทเรียน 8 โมดูล** ครอบคลุมครบทุกโมดูลของ `itext 9.8.2` (`kernel`, `layout`, `io`, `forms`, `barcodes`, `sign`, `svg`, `pdfa`, `pdfua`) + `itext.bouncy-castle-adapter 9.8.2`:
  - **Module 1 (Typography — 8 บท):** Font (ภาษาไทย Sarabun), Text, Paragraph, Alignment, LineSeparator & TabStops, Text Effects (`STROKE`/`FILL_STROKE`/Skew/Badge), Multi-Column (`ColumnDocumentRenderer`), Thai Typography Showcase (Free/AGPL)
  - **Module 2 (Layout — 7 บท):** DIV, Header, Footer (หน้า X จาก Y), Page Size (A4, Landscape, A5, Custom 80mm), Fixed Positioning, Page Background & Certificate, Fixed Bottom Payment Slip & Auto-Overflow
  - **Module 3 (Tables — 6 บท):** Table, Column, Row, Cell, Merge Cell (`rowspan`, `colspan`), Multi-Page Large Table & Nested Table
  - **Module 4 (Security — 5 บท):** Encrypt (AES-256), Encrypt Permission (`ZapfDingbats` + Bitwise flags), Decrypt, Watermark (เหนือข้อความ / หลังข้อความ), Image Watermark & Rubber Stamp
  - **Module 5 (Digital Sign — 4 บท):** Digital Sign with `.p12` (รูป + ฟอนต์ไทย + เหตุผล/ตำแหน่ง + Lock), Multi-Sign (3 คนต่อเนื่อง), Verify Digital Signature (`SignatureUtil`), Custom Signature Card (`SignatureFieldAppearance` + QR ในกรอบ)
  - **Module 6 (Media, Graphics & Barcodes — 9 บท):** Image, List & Nested List, Link & Bookmark (Outline), PDF Annotations (Sticky Note & Highlight), QR Code ภาษาไทย (UTF-8) & Barcode 128, QR มีโลโก้ตรงกลาง & Multi-Barcodes (EAN-13/Code39/PDF417), Vector Graphics Gallery 6 แบบ, PDF Template Overlay, SVG Vector to PDF (`itext.svg`)
  - **Module 7 (Advanced — 11 บท):** Interactive AcroForm, Fill & Flatten AcroForm, Merge & Split PDF, Extract Text & Metadata, PDF Version (`1.4`/`1.7`/`2.0`), File Attachment, Extract Attachment, Page Manipulation (2-Up & Rotate), PDF Layers / OCG, Capstone e-Tax Invoice ครบวงจร, PDF/A-3b Archival Standard (`itext.pdfa`)
  - **Module 8 (ฟีเจอร์ใหม่ iText Core 9.x — 9 บท):** Flexbox Layout (`FlexContainerRenderer`), Layout Transformations (`Rotate`/`Scale`/`Skew`), Radial Gradient & SVG `<mask>`, Interactive Footnotes (2-way links), Smart `PageResizer`, PDF 2.0 AES-GCM & MAC Integrity (ISO/TS 32003/32004), PDF/UA-2 Accessibility & WCAG Color Contrast, Signature Validation Module (`ValidatorChainBuilder`), Post-Quantum Digital Signature (`ML-DSA-65` / NIST FIPS 204)
- **แบบทดสอบ 15 ชุด** (ปรนัย + โจทย์ปฏิบัติ) และ **เฉลย 15 ชุด** ที่กดโหลดเข้า Editor รันได้ทันที
- **Monaco Editor (VS Code Engine):** แยกสี Syntax C# เหมือน VS Code พร้อมคอมไพล์และรันจริงด้วย **Roslyn**
- **Rich Text Editor (Quill.js):** พิมพ์จัดรูปแบบ แทรก DIV/Table ตั้งค่า Header/Footer/Watermark/Encrypt/Digital Sign แล้วสร้างไฟล์ PDF จริงพร้อมแปลงเป็นโค้ด C# ให้ดูได้
- **Decrypt PDF Tool:** อัปโหลดไฟล์ PDF ที่เข้ารหัสแล้วถอดรหัสในหน้าเว็บ
- **Live PDF Preview & Download:** แสดงผล PDF ทันทีในเบราว์เซอร์

## วิธีรันโปรเจ็ค

ต้องติดตั้ง [.NET 10 SDK](https://dotnet.microsoft.com/download) ก่อน จากนั้นรันคำสั่ง:

```bash
dotnet watch run --urls http://localhost:5088
```

เปิดเบราว์เซอร์ไปที่ `http://localhost:5088`

## เวอร์ชันและการใช้งานแบบฟรี (Open Source / AGPL)
โปรเจ็คนี้ใช้ **iText Core 9.8.2** (`itext 9.8.2` + `itext.bouncy-castle-adapter 9.8.2`) แบบ Free / Open Source (AGPL) โดยไม่ใช้ add-on เชิงพาณิชย์ (`pdfCalligraph`) จึงไม่ต้องใช้ไฟล์ License Key สามารถโคลนและรันเพื่อเรียนรู้ได้ทันที

> **หมายเหตุ:** ระบบจะสร้างไฟล์ใบรับรองทดสอบ `Assets/Certs/demo.p12` (รหัสผ่าน `123456`) ให้อัตโนมัติตอนสตาร์ทแอป
