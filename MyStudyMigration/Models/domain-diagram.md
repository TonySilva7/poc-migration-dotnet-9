# Diagrama de Relacionamento - Livros e Autores

```mermaid
classDiagram
    Author "1" --o "*" Book : "Autor pode ter vários livros"
    Book "*" --o "1" Author : "Livro tem um autor"
    Book "1" --o "1" BookDetail : "Livro tem 1 detalhe"
    BookDetail "1" --o "1" Book : "Detalhe pertence a 1 livro"
    Book "*" --o "*" Category : "Visão lógica: muitos-para-muitos"
    Book "1" --o "*" BookCategory : "Livro aparece em várias associações"
    Category "1" --o "*" BookCategory : "Categoria aparece em várias associações"
    BookCategory "*" --o "1" Book : "Join aponta para Book"
    BookCategory "*" --o "1" Category : "Join aponta para Category"

    class Author {
        int Id
        string Name
        string? Email
        DateTime? BirthDate
        ICollection<Book> Books
    }
    class Book {
        int Id
        string Title
        string? ISBN
        int PublicationYear
        decimal Price
        int AuthorId
        Author? Author
        BookDetail? BookDetail
        ICollection<Category> Categories
    }
    class BookCategory {
        int BookId
        Book Book
        int CategoryId
        Category Category
    }
    class BookDetail {
        int Id
        string? Synopsis
        int? NumberOfPages
        string? Publisher
        string? Language
        int BookId
        Book? Book
    }
    class Category {
        int Id
        string Name
        string? Description
        ICollection<Book> Books
    }
```

---

**Legenda:**
- `1 --o *` = Um para muitos
- `* --o *` = Muitos para muitos (visão conceitual)
- `1 --o *` + entidade extra = Join table (implementação física)
- `1 --o 1` = Um para um
