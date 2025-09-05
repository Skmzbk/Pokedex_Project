using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Flex_Grid : LayoutGroup
{
    public enum FitType
    {
        Uniforme,
        Width,
        Height,
        FixedRows,
        FixedColumns
    }

    public FitType fitType;

    public int filas;
    public int columnas;
    public Vector2 tamanoZelda;
    public Vector2 espaciado;

    public bool fitX, fitY;

    public override void CalculateLayoutInputHorizontal()
    {
        base.CalculateLayoutInputHorizontal();

        if (fitType == FitType.Width || fitType == FitType.Height || fitType == FitType.Uniforme)
        {
            fitX = true;
            fitY = true;

            float sqrRT = Mathf.Sqrt(transform.childCount);
            filas = Mathf.CeilToInt(sqrRT);
            columnas = Mathf.CeilToInt(sqrRT);
        }

        if (fitType == FitType.Width || fitType ==FitType.FixedColumns)
        {
            filas = Mathf.CeilToInt(transform.childCount / (float)columnas);
        }
        if (fitType == FitType.Height || fitType == FitType.FixedRows)
        {
            columnas = Mathf.CeilToInt(transform.childCount / (float)filas);
        }

        float parentWidth = rectTransform.rect.width;
        float parentHeight = rectTransform.rect.height;

        float cellWidth = parentWidth / (float)columnas - ((espaciado.x / (float)columnas) * 2) - (padding.left / (float) columnas) - (padding.right / (float)columnas);
        float cellHeight = parentHeight / (float)filas - ((espaciado.y / (float)filas) * 2) - (padding.top / (float)filas) - (padding.bottom / (float)filas);

        tamanoZelda.x = fitX ? cellWidth : tamanoZelda.x;
        tamanoZelda.y = fitY ? cellHeight : tamanoZelda.y;

        int columnCount = 0;
        int rowCount = 0;

        for (int i = 0; i < rectChildren.Count; i++)
        {

            rowCount = i / columnas;
            columnCount = i % columnas;

            var item = rectChildren[i];

            var xPos = (tamanoZelda.x * columnCount) + (espaciado.x * columnCount) + padding.left;
            var yPos = (tamanoZelda.y * rowCount) + (espaciado.y*rowCount) + padding.top;

            SetChildAlongAxis(item, 0, xPos, tamanoZelda.x);
            SetChildAlongAxis(item, 1, yPos, tamanoZelda.y);

        }

    }

    public override void CalculateLayoutInputVertical()
    {
        
    }

    public override void SetLayoutHorizontal()
    {
        
    }

    public override void SetLayoutVertical()
    {
        
    }
}
