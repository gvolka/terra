using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class Bound : MonoBehaviour
{
    public Texture2D map;

    void Start()
    {

    }

    void Update()
    {
        if (Input.GetKeyDown("space"))
        {

            GameObject pic = transform.gameObject;
            Mesh planeMesh = pic.GetComponent<MeshFilter>().mesh;
            Bounds bounds = planeMesh.bounds;
            float boundsX = transform.localScale.x * bounds.size.x;
            float boundsZ = transform.localScale.z * bounds.size.z;
            float stx = transform.position.x - boundsX / 2;
            float stz = transform.position.z - boundsZ / 2;

            Transform[] tiles = GameObject.Find("Generator").GetComponentsInChildren<Transform>();
            print(tiles.Length);
            foreach (Transform tile in tiles)
            {

                float colx = (tile.position.x - stx) / boundsX * map.width;
                float colz = (tile.position.z - stz) / boundsZ * map.height;

                if ((int)colx < map.width && (int)colz < map.height)
                {
                    Color color = map.GetPixel(map.width - (int)colx, map.height - (int)colz);
                    if (color != Color.white)
                    {
                        tile.gameObject.SetActive(false);
                    }
                }
            }

            /*
                        float enx = transform.position.x + boundsX / 2;
                        float enz = transform.position.z + boundsZ / 2;

                        Color[] pixels = map.GetPixels(0, 0, map.width, map.height);
                        Array.Reverse(pixels);

                        int scale = 10;
                        int mulx = map.width / scale;
                        int muly = map.height / scale;

                        List<int> check = new List<int>();

                        for (int i = 0, x = 0; x < map.width; i++, x += scale)
                        {
                            for (int j = 0, y = 0; y < map.height; j++, y += scale)
                            {
                                Color color = pixels[(x * map.width) + y];

                                int locx = (int)(i / (float)mulx * boundsX + stx);
                                int locy = (int)(j / (float)muly * boundsZ + stz);

                                int num = locx * 10000 + locy;
                                if (!check.Contains(num))
                                {
                                    GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                                    obj.transform.position = new Vector3(locx, color.grayscale * height, locy);
                                    obj.GetComponent<Renderer>().material.color = color;
                                    check.Add(num);
                                }

                            }
                        }
            */



        }
    }
}
