# Permisiuni pe roluri

Legendă: ✅ are voie · ❌ nu are voie

Tip: **rol** = se verifică doar rolul (`[Authorize(Roles = ...)]`);
**relație** = se verifică și legătura cu datele (cursul lui, înscris la curs, review-ul lui).

| Acțiune | Vizitator | Student | Instructor | Admin | Tip |
|---|---|---|---|---|---|
| Vede catalogul, prezentarea cursurilor și review-urile | ✅ | ✅ | ✅ | ✅ | rol |
| Caută, filtrează și sortează cursuri | ✅ | ✅ | ✅ | ✅ | rol |
| Se înscrie la un curs | ❌ → Logare | ✅ o singură dată, dacă mai sunt locuri | ✅ doar la cursurile altora, o singură dată, dacă mai sunt locuri | ❌ | relație |
| Wishlist și pagina „Cursurile mele” | ❌ → Logare | ✅ doar ale lui | ✅ doar ale lui | ❌ | relație |
| Vede conținutul lecțiilor | ❌ | doar la cursurile la care e înscris | la cursurile proprii și la cele la care e înscris | ✅ toate | relație |
| Marchează o lecție ca „Parcursă” | ❌ | doar la cursurile la care e înscris | doar la cursurile la care e înscris | ❌ | relație |
| Vede progresul | ❌ | doar pe al lui | pe al lui și al studenților de la cursurile proprii | ✅ al tuturor | relație |
| Scrie, editează, șterge review-uri | ❌ | doar ale lui, la cursurile la care e înscris | doar ale lui, la cursurile la care e înscris | ✅ poate șterge orice review | relație |
| Trimite cerere de instructor | ❌ | ✅ doar dacă nu are o cerere în așteptare | ❌ (e deja instructor) | ❌ | relație |
| Vede starea propriei cereri | ❌ | ✅ | ✅ | ✅ vede toate cererile | relație |
| Propune un curs | ❌ | ❌ | ✅ intră „În așteptare” | ✅ | rol |
| Editează / șterge un curs | ❌ | ❌ | doar cursurile proprii; editarea datelor cere o nouă aprobare | ✅ orice curs | relație |
| Adaugă / editează lecții | ❌ | ❌ | doar la cursurile proprii, fără nouă aprobare | ✅ | relație |
| Vede feedback-ul adminului pe pagina cursului | ❌ | ❌ | la cursurile proprii | ✅ (îl scrie) | relație |
| Aprobă / respinge cursuri, cu feedback | ❌ | ❌ | ❌ | ✅ | rol |
| Aprobă / respinge cereri de instructor | ❌ | ❌ | ❌ | ✅ | rol |
| CRUD categorii | ❌ | ❌ | ❌ | ✅ | rol |
| Gestionează utilizatori și roluri | ❌ | ❌ | ❌ | ✅ | rol |