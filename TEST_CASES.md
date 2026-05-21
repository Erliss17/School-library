# Test Table Examples

| ID | Test case | Steps | Expected result |
| --- | --- | --- | --- |
| T1 | Login success | Enter `admin` and `admin123`, click Login | Dashboard opens and shows the logged-in admin |
| T2 | Wrong password | Enter `admin` and an incorrect password | Error message appears and login stays open |
| T3 | Add new book | Open Books, enter valid book data, click Add | Book appears in the grid |
| T4 | Validation without title | Open Books, leave Title empty, click Add | Validation warning appears |
| T5 | Borrow available book | Open Loans, select available book/member, save loan | Loan is saved and book `AvailableQty` decreases by 1 |
| T6 | Borrow unavailable book | Set a book `AvailableQty` to 0, try to borrow it | Warning blocks the loan |
| T7 | Return book | Open Returns, select borrowed loan, click Return Book | Loan status updates and book `AvailableQty` increases by 1 |
| T8 | Search book | Open Books, search by title or author | Matching books appear in the grid |
| T9 | Late loans report | Create a loan with past expected return date, open Reports > Late Returns | Late loan appears with days late |
| T10 | Delete book with active loans | Select a book with an active loan, click Delete | Delete is blocked with a warning |
