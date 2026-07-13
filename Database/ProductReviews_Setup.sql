USE ProductReviewsDB;
GO

IF OBJECT_ID('dbo.ProductReviews', 'U') IS NOT NULL
    DROP TABLE dbo.ProductReviews;
GO

CREATE TABLE dbo.ProductReviews
(
    ReviewID        INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName    NVARCHAR(100)   NOT NULL,
    ReviewText      NVARCHAR(MAX)   NOT NULL,
    SentimentResult NVARCHAR(20)    NOT NULL DEFAULT (N'Gözləmədədir'),
    CreatedAt       DATETIME        NOT NULL DEFAULT (GETDATE())
);
GO

INSERT INTO dbo.ProductReviews (CustomerName, ReviewText)
VALUES
    (N'Aynur Məmmədova', N'Bu məhsuldan çox məmnun qaldım! Keyfiyyəti gözlədiyimdən daha yaxşı idi, çatdırılma da sürətli oldu. Hər kəsə tövsiyə edirəm.'),
    (N'Elvin Qasımov', N'Məhsul aldığım kimi çıxmadı, qutu açılanda artıq zədəli idi. Müştəri xidməti ilə əlaqə saxlamaq da çox çətin oldu. Ümumiyyətlə məyus oldum.'),
    (N'Səbinə Hüseynova', N'Məhsulun dizaynı və keyfiyyəti gözəldir, amma qiyməti bir az bahadır. Çatdırılma da gecikdi, lakin son nəticədə razı qaldım.'),
    (N'Tural İbrahimov', N'Əla məhsuldur, istifadəsi asandır və çox davamlıdır. Qablaşdırma da səliqəli idi. Yenidən alacağam.'),
    (N'Günay Əliyeva', N'Təəssüf ki, məhsul təsvirdə göstərildiyi kimi işləmir. İki gündən sonra artıq nasaz oldu. Pul geri qaytarılmasını tələb edirəm.'),
    (N'Rəşad Nəbiyev', N'Funksionallığı yaxşıdır, lakin quraşdırma təlimatı çox anlaşılmaz yazılıb. Dəstək xidməti sual verdikdə köməkçi oldu.');
GO

SELECT * FROM dbo.ProductReviews;
GO