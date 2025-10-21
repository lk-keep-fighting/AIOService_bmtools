从roles的分支，用于前后端迁移到新的业务模型协议

# docker运行
docker run --name ydtpt4_1_0 -d -p 5000:5000 -v /aio/lowcode-adv/appsettings.json:/app/appsettings.json -v /aio/lowcode-adv/uploadfiles:/app/UploadFiles dreamerdll626/aioservice:0.4.1.0