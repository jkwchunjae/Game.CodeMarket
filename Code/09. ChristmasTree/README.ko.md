# 크리스마스 트리

[English](README.md)

겨울에 크리스마스 트리가 문제다.

겨울에 트리 주문이 너무 많이 들어오는데,   
겨울을 버리자니 겨울에 비싼 술 주문이 들어온다.   
겨울에 매출을 끌어올려야 하는거 아닌가? 하는 생각이 들었다.

**겨울을 포기할 수 없다.**

![alt text](image.png)

## 크리스마스 트리는 1칸당 1개씩이다.

공간 효율이 너무 낮지만 어쩔 수 없다.   
트리 전용 공간을 만들었다.

가장 오른쪽 공간을 크리스마스 선반으로 가득 채웠다.   
이렇게 해서라도 공급을 하는게 가장 중요하다고 생각했다.

## 리펙토링

지금까지는 로봇이 지나다니는 관점의 구현을 했다.   
`CellProductPair`객체가 그 역할을 했다.   
선반이 2칸 짜리라면 객체가 2개였다.   
`CellProductPair`객체는 완전히 삭제했다.

### 선반(진열대)기준으로 코드 개선

`ShelfData`라는 것을 만들었다.   
선반 하나가 객체 하나이다.   
2칸짜리 선반이라면 객체가 1개만 생긴다.   

```
record PickupData(Product Product, MyCell Position, Direction Direction);
record ShelfData(ProductData ProductData, MyCell[] Positions, PickupData[] Pickup)
{
    public Product Product => ProductData.Product;
    public int Size => ProductData.ShelfSize;
    public int Capacity => ProductData.ShelfCapacity;
    public int Stock => store.GetStock(Positions[0].X, Positions[0].Y);
    public int EmptyCount => ProductData.ShelfCapacity - Stock;
    public bool IsEmpty => Stock == 0;
    public bool IsFull => Stock >= ProductData.ShelfCapacity;
    public Direction PickDirection => Pickup[0].Direction;
}
```

### 선반 그룹 (ShelfGroup)

그림을 보면 선반 그룹이 총 5개 있다.   
로봇이 들어가서 한 바퀴 돌수 있는 단위가 선반 그룹이다.

`ShelfData`와 결합하여 선반 그룹에 몇 개의 재고가 남아있는지 파악할 수 있다.   
내가 원하는 수량을 얻으려면 얼만큼 깊숙히 들어가야 하는지 알 수 있다.

## 데이지

![alt text](image-1.png)

가장 효율이 좋은 아이템이다.   
남는 공간은 이것으로 꽉 채우는게 이득이다.   
최대한 공간과 동선을 짜내서 데이지를 채우는게 목표이다.


## Rank 17 !

![alt text](image-2.png)

[(Prev) 08. Graph](../08.%20Graph/README.ko.md)   
[(Next) 10. SingleLine](../10.%20SingleLine/README.ko.md)