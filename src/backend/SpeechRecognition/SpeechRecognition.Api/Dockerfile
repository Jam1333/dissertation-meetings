# Use official PyTorch runtime (torch 2.8.0 included)
FROM pytorch/pytorch:2.8.0-cuda12.8-cudnn9-runtime

WORKDIR /app

# Install ffmpeg (smallest possible, clean apt lists)
RUN apt-get update && \
    apt-get install -y --no-install-recommends ffmpeg && \
    rm -rf /var/lib/apt/lists/*

# Copy requirements
COPY requirements.txt .

# Install the rest Python deps (no-cache-dir to avoid pip cache in image)
RUN pip install --no-cache-dir -r requirements.txt

# Copy app code (keeps cache for deps stable)
COPY . .

EXPOSE 5100
CMD ["python", "main.py"]
