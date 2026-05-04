from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel
from ultralytics import YOLO
import cv2
import numpy as np
import uvicorn
import base64

app = FastAPI()


app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

model = YOLO("best.pt")
PIKSEL_MM_ORANI = 0.26 

class ResimVerisi(BaseModel):
    resim_base64: str

@app.post("/analiz")
async def resmi_analiz_et(veri: ResimVerisi):
    resim_bytes = base64.b64decode(veri.resim_base64)
    nparr = np.frombuffer(resim_bytes, np.uint8)
    img = cv2.imdecode(nparr, cv2.IMREAD_COLOR)

    tespit_edilenler = []
    sonuclar = model.predict(img, conf=0.40)

    for box in sonuclar[0].boxes:
        sinif_id = int(box.cls[0])
        sinif_adi = model.names[sinif_id]

        if sinif_adi.lower() in ["glass", "cam", "şişe"]:
            continue
            
        x1, y1, x2, y2 = box.xyxy[0].tolist()
        genislik_mm = (x2 - x1) * PIKSEL_MM_ORANI
        yukseklik_mm = (y2 - y1) * PIKSEL_MM_ORANI
        
        tespit_edilenler.append({
            "sinif": sinif_adi,
            "guven_skoru": round(float(box.conf[0]), 3),
            "boyutlar_mm": {"genislik": round(genislik_mm, 2), "yukseklik": round(yukseklik_mm, 2)},
            "koordinatlar": {"x": int(x1), "y": int(y1), "w": int(x2-x1), "h": int(y2-y1)}
        })

    return {"islem_durumu": "basarili", "tespitler": tespit_edilenler}

if __name__ == "__main__":
    uvicorn.run(app, host="127.0.0.1", port=8000)