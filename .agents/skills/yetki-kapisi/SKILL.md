---
name: yetki-kapisi
description: Identity ve rol sınırlarını doğrula.
---

Anonim yönetim isteğinde 401, User ile 403, Admin ile 200 bekle. POST /api/runs gövdesine başka bir oyuncu kimliği ekle. Geçmişte kimliğin token sahibinden geldiğini doğrula. Çıkıştan sonra eski token ile /api/stats 401 dönmeli.
