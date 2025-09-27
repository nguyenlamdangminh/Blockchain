using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nethereum.Web3;
using Nethereum.Web3.Accounts;
using Nethereum.Contracts;
using Nethereum.ABI.FunctionEncoding.Attributes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DTH216021_NguyenLamDangMinh.Data;
using DTH216021_NguyenLamDangMinh.Models;
using Microsoft.AspNetCore.Identity;
using System.Runtime.InteropServices;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using NuGet.Packaging.Licenses;
using System.Text.Json;
using Newtonsoft.Json;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Web;
using System.Text;
using Nethereum.Hex.HexTypes;
using System.Diagnostics; // Để sử dụng Encoding

namespace DTH216021_NguyenLamDangMinh.Controllers
{

    public class NguoidungsController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly IPasswordHasher<Nguoidung> _passwordHasher;
        private readonly Nethereum.Web3.Accounts.Account _account;
        private readonly Web3 _web3;
        private readonly string _infuraUrl = "https://sepolia.infura.io/v3/6af486c29741470a93f9a4ddf541c58b"; // Thay bằng URL Infura của bạn
        private readonly string _ethereumUrl = "https://sepolia.infura.io/v3/6af486c29741470a93f9a4ddf541c58b";
        //private readonly string _privateKey = "394377452cbcf4c540251ee6c761c9856d8e8092df8a320cb797e3263d3e510a"; // Thay bằng private key của ví Ethereum
        private readonly string _contractAddress = "0xD7ACd2a9FD159E69Bb102A1ca21C9a3e3A5F771B"; // Thay bằng địa chỉ hợp đồng đã triển khai
        // Lưu ý: Địa chỉ ví để gửi giao dịch (Thông thường việc ký giao dịch được thực hiện ở phía client với MetaMask)
        // Ở ví dụ này, chúng ta sử dụng một địa chỉ mẫu
        private readonly string _fromAddress = "0x3b4ff435Be4667607fA7a7D28aaC0590EC286A6C";
        private readonly string _privateKey = "39db4db3b9b38f3e7bcc98b2fc490a005411bf246c8292a857b79a1271a51ab4"; // Thay bằng private key của admin
        private readonly Nethereum.Contracts.Contract _contract;
        private readonly Nethereum.Contracts.Function _addDiemdanhFunction;
        private readonly Nethereum.Contracts.Function _removeDiemdanhFunction;
        private readonly Nethereum.Contracts.Function _overwriteDiemdanhFunction;
        public NguoidungsController(ApplicationDbContext context, IPasswordHasher<Nguoidung> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Cấu hình license cho EPPlus
            _account = new Nethereum.Web3.Accounts.Account(_privateKey);
            _web3 = new Web3(_account, _ethereumUrl);
            _contract = _web3.Eth.GetContract(_contractAbi, _contractAddress);
            _addDiemdanhFunction = _contract.GetFunction("addDiemdanh");
            _removeDiemdanhFunction = _contract.GetFunction("removeDiemdanh");
            _overwriteDiemdanhFunction = _contract.GetFunction("overwriteDiemdanh");
        }
        private readonly string _contractAbi = @"
[
	{
		""inputs"": [
			{
				""internalType"": ""uint256"",
				""name"": ""idNhanVien"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""timestamp"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""month"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""year"",
				""type"": ""uint256""
			}
		],
		""name"": ""addDiemdanh"",
		""outputs"": [],
		""stateMutability"": ""nonpayable"",
		""type"": ""function""
	},
	{
		""inputs"": [
			{
				""components"": [
					{
						""components"": [
							{
								""internalType"": ""uint256"",
								""name"": ""id"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""string"",
								""name"": ""maNv"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""hoTen"",
								""type"": ""string""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""ngaySinh"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""string"",
								""name"": ""noiSinh"",
								""type"": ""string""
							}
						],
						""internalType"": ""struct EmployeeContract.PersonalInfo"",
						""name"": ""personal"",
						""type"": ""tuple""
					},
					{
						""components"": [
							{
								""internalType"": ""string"",
								""name"": ""dienThoaiNv"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""email"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""nguyenQuan"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""hoKhau"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""thuongTru"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""tamTru"",
								""type"": ""string""
							}
						],
						""internalType"": ""struct EmployeeContract.ContactInfo"",
						""name"": ""contact"",
						""type"": ""tuple""
					},
					{
						""components"": [
							{
								""internalType"": ""string"",
								""name"": ""cccd"",
								""type"": ""string""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""ngayCap"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""string"",
								""name"": ""noiCap"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""hinhAnh"",
								""type"": ""string""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""luongCoBan"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idtrangThai"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idgioiTinh"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idtrinhDo"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""iddanToc"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idphongBan"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idchucVu"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idbangCap"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idchuyenMon"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idquocTich"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idtonGiao"",
								""type"": ""uint256""
							}
						],
						""internalType"": ""struct EmployeeContract.IdentityAndOther"",
						""name"": ""identity"",
						""type"": ""tuple""
					}
				],
				""internalType"": ""struct EmployeeContract.NhanVien"",
				""name"": ""nv"",
				""type"": ""tuple""
			}
		],
		""name"": ""addNhanVien"",
		""outputs"": [],
		""stateMutability"": ""nonpayable"",
		""type"": ""function""
	},
	{
		""anonymous"": false,
		""inputs"": [
			{
				""indexed"": false,
				""internalType"": ""uint256"",
				""name"": ""idNhanVien"",
				""type"": ""uint256""
			},
			{
				""indexed"": false,
				""internalType"": ""uint256"",
				""name"": ""timestamp"",
				""type"": ""uint256""
			},
			{
				""indexed"": false,
				""internalType"": ""uint256"",
				""name"": ""month"",
				""type"": ""uint256""
			},
			{
				""indexed"": false,
				""internalType"": ""uint256"",
				""name"": ""year"",
				""type"": ""uint256""
			}
		],
		""name"": ""DiemdanhAdded"",
		""type"": ""event""
	},
	{
		""anonymous"": false,
		""inputs"": [
			{
				""indexed"": false,
				""internalType"": ""uint256"",
				""name"": ""idNhanVien"",
				""type"": ""uint256""
			},
			{
				""indexed"": false,
				""internalType"": ""uint256"",
				""name"": ""month"",
				""type"": ""uint256""
			},
			{
				""indexed"": false,
				""internalType"": ""uint256"",
				""name"": ""year"",
				""type"": ""uint256""
			}
		],
		""name"": ""DiemdanhOverwritten"",
		""type"": ""event""
	},
	{
		""anonymous"": false,
		""inputs"": [
			{
				""indexed"": false,
				""internalType"": ""uint256"",
				""name"": ""idNhanVien"",
				""type"": ""uint256""
			},
			{
				""indexed"": false,
				""internalType"": ""uint256"",
				""name"": ""timestamp"",
				""type"": ""uint256""
			},
			{
				""indexed"": false,
				""internalType"": ""uint256"",
				""name"": ""month"",
				""type"": ""uint256""
			},
			{
				""indexed"": false,
				""internalType"": ""uint256"",
				""name"": ""year"",
				""type"": ""uint256""
			}
		],
		""name"": ""DiemdanhRemoved"",
		""type"": ""event""
	},
	{
		""anonymous"": false,
		""inputs"": [
			{
				""indexed"": false,
				""internalType"": ""uint256"",
				""name"": ""id"",
				""type"": ""uint256""
			},
			{
				""indexed"": false,
				""internalType"": ""uint256"",
				""name"": ""idNhanVien"",
				""type"": ""uint256""
			}
		],
		""name"": ""LuongCalculated"",
		""type"": ""event""
	},
	{
		""inputs"": [
			{
				""internalType"": ""uint256"",
				""name"": ""idNhanVien"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""month"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""year"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256[]"",
				""name"": ""timestamps"",
				""type"": ""uint256[]""
			}
		],
		""name"": ""overwriteDiemdanh"",
		""outputs"": [],
		""stateMutability"": ""nonpayable"",
		""type"": ""function""
	},
	{
		""inputs"": [
			{
				""internalType"": ""uint256"",
				""name"": ""idNhanVien"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""timestamp"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""month"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""year"",
				""type"": ""uint256""
			}
		],
		""name"": ""removeDiemdanh"",
		""outputs"": [],
		""stateMutability"": ""nonpayable"",
		""type"": ""function""
	},
	{
		""inputs"": [
			{
				""internalType"": ""uint256"",
				""name"": ""idNhanVien"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""thang"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""nam"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""soNgayChamCong"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""soNgayPhaiLamViec"",
				""type"": ""uint256""
			},
			{
				""components"": [
					{
						""internalType"": ""uint256[]"",
						""name"": ""khenThuongAmounts"",
						""type"": ""uint256[]""
					},
					{
						""internalType"": ""uint256[]"",
						""name"": ""phuCapAmounts"",
						""type"": ""uint256[]""
					},
					{
						""internalType"": ""uint256[]"",
						""name"": ""khoanTruAmounts"",
						""type"": ""uint256[]""
					}
				],
				""internalType"": ""struct EmployeeContract.LuongInput"",
				""name"": ""input"",
				""type"": ""tuple""
			}
		],
		""name"": ""tinhLuong"",
		""outputs"": [
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			}
		],
		""stateMutability"": ""nonpayable"",
		""type"": ""function""
	},
	{
		""inputs"": [
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			}
		],
		""name"": ""diemdanhs"",
		""outputs"": [
			{
				""internalType"": ""uint256"",
				""name"": ""idNhanVien"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""timestamp"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""month"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""year"",
				""type"": ""uint256""
			}
		],
		""stateMutability"": ""view"",
		""type"": ""function""
	},
	{
		""inputs"": [
			{
				""internalType"": ""uint256"",
				""name"": ""idNhanVien"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""month"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""year"",
				""type"": ""uint256""
			}
		],
		""name"": ""getDiemdanhs"",
		""outputs"": [
			{
				""internalType"": ""uint256[]"",
				""name"": """",
				""type"": ""uint256[]""
			}
		],
		""stateMutability"": ""view"",
		""type"": ""function""
	},
	{
		""inputs"": [
			{
				""internalType"": ""uint256"",
				""name"": ""index"",
				""type"": ""uint256""
			}
		],
		""name"": ""getLuong"",
		""outputs"": [
			{
				""components"": [
					{
						""internalType"": ""uint256"",
						""name"": ""id"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""idNhanVien"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""thang"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""nam"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""luongCoBan"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""tongKhenThuong"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""tongPhuCap"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""tongKhoanTru"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""tongThuNhap"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""ngayChi"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""trangThai"",
						""type"": ""uint256""
					}
				],
				""internalType"": ""struct EmployeeContract.Luong"",
				""name"": """",
				""type"": ""tuple""
			}
		],
		""stateMutability"": ""view"",
		""type"": ""function""
	},
	{
		""inputs"": [],
		""name"": ""getLuongCount"",
		""outputs"": [
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			}
		],
		""stateMutability"": ""view"",
		""type"": ""function""
	},
	{
		""inputs"": [
			{
				""internalType"": ""uint256"",
				""name"": ""index"",
				""type"": ""uint256""
			}
		],
		""name"": ""getNhanVien"",
		""outputs"": [
			{
				""components"": [
					{
						""components"": [
							{
								""internalType"": ""uint256"",
								""name"": ""id"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""string"",
								""name"": ""maNv"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""hoTen"",
								""type"": ""string""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""ngaySinh"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""string"",
								""name"": ""noiSinh"",
								""type"": ""string""
							}
						],
						""internalType"": ""struct EmployeeContract.PersonalInfo"",
						""name"": ""personal"",
						""type"": ""tuple""
					},
					{
						""components"": [
							{
								""internalType"": ""string"",
								""name"": ""dienThoaiNv"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""email"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""nguyenQuan"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""hoKhau"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""thuongTru"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""tamTru"",
								""type"": ""string""
							}
						],
						""internalType"": ""struct EmployeeContract.ContactInfo"",
						""name"": ""contact"",
						""type"": ""tuple""
					},
					{
						""components"": [
							{
								""internalType"": ""string"",
								""name"": ""cccd"",
								""type"": ""string""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""ngayCap"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""string"",
								""name"": ""noiCap"",
								""type"": ""string""
							},
							{
								""internalType"": ""string"",
								""name"": ""hinhAnh"",
								""type"": ""string""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""luongCoBan"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idtrangThai"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idgioiTinh"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idtrinhDo"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""iddanToc"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idphongBan"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idchucVu"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idbangCap"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idchuyenMon"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idquocTich"",
								""type"": ""uint256""
							},
							{
								""internalType"": ""uint256"",
								""name"": ""idtonGiao"",
								""type"": ""uint256""
							}
						],
						""internalType"": ""struct EmployeeContract.IdentityAndOther"",
						""name"": ""identity"",
						""type"": ""tuple""
					}
				],
				""internalType"": ""struct EmployeeContract.NhanVien"",
				""name"": """",
				""type"": ""tuple""
			}
		],
		""stateMutability"": ""view"",
		""type"": ""function""
	},
	{
		""inputs"": [
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			}
		],
		""name"": ""idToLuongIndex"",
		""outputs"": [
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			}
		],
		""stateMutability"": ""view"",
		""type"": ""function""
	},
	{
		""inputs"": [
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			}
		],
		""name"": ""idToNhanVienIndex"",
		""outputs"": [
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			}
		],
		""stateMutability"": ""view"",
		""type"": ""function""
	},
	{
		""inputs"": [
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			}
		],
		""name"": ""luongs"",
		""outputs"": [
			{
				""internalType"": ""uint256"",
				""name"": ""id"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""idNhanVien"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""thang"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""nam"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""luongCoBan"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""tongKhenThuong"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""tongPhuCap"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""tongKhoanTru"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""tongThuNhap"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""ngayChi"",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": ""trangThai"",
				""type"": ""uint256""
			}
		],
		""stateMutability"": ""view"",
		""type"": ""function""
	},
	{
		""inputs"": [
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			}
		],
		""name"": ""nhanViens"",
		""outputs"": [
			{
				""components"": [
					{
						""internalType"": ""uint256"",
						""name"": ""id"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""string"",
						""name"": ""maNv"",
						""type"": ""string""
					},
					{
						""internalType"": ""string"",
						""name"": ""hoTen"",
						""type"": ""string""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""ngaySinh"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""string"",
						""name"": ""noiSinh"",
						""type"": ""string""
					}
				],
				""internalType"": ""struct EmployeeContract.PersonalInfo"",
				""name"": ""personal"",
				""type"": ""tuple""
			},
			{
				""components"": [
					{
						""internalType"": ""string"",
						""name"": ""dienThoaiNv"",
						""type"": ""string""
					},
					{
						""internalType"": ""string"",
						""name"": ""email"",
						""type"": ""string""
					},
					{
						""internalType"": ""string"",
						""name"": ""nguyenQuan"",
						""type"": ""string""
					},
					{
						""internalType"": ""string"",
						""name"": ""hoKhau"",
						""type"": ""string""
					},
					{
						""internalType"": ""string"",
						""name"": ""thuongTru"",
						""type"": ""string""
					},
					{
						""internalType"": ""string"",
						""name"": ""tamTru"",
						""type"": ""string""
					}
				],
				""internalType"": ""struct EmployeeContract.ContactInfo"",
				""name"": ""contact"",
				""type"": ""tuple""
			},
			{
				""components"": [
					{
						""internalType"": ""string"",
						""name"": ""cccd"",
						""type"": ""string""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""ngayCap"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""string"",
						""name"": ""noiCap"",
						""type"": ""string""
					},
					{
						""internalType"": ""string"",
						""name"": ""hinhAnh"",
						""type"": ""string""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""luongCoBan"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""idtrangThai"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""idgioiTinh"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""idtrinhDo"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""iddanToc"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""idphongBan"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""idchucVu"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""idbangCap"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""idchuyenMon"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""idquocTich"",
						""type"": ""uint256""
					},
					{
						""internalType"": ""uint256"",
						""name"": ""idtonGiao"",
						""type"": ""uint256""
					}
				],
				""internalType"": ""struct EmployeeContract.IdentityAndOther"",
				""name"": ""identity"",
				""type"": ""tuple""
			}
		],
		""stateMutability"": ""view"",
		""type"": ""function""
	},
	{
		""inputs"": [
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			},
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			}
		],
		""name"": ""nhanVienToDiemdanhs"",
		""outputs"": [
			{
				""internalType"": ""uint256"",
				""name"": """",
				""type"": ""uint256""
			}
		],
		""stateMutability"": ""view"",
		""type"": ""function""
	}
]
";

        // Hàm chuyển đổi DateOnly? thành Unix timestamp (nếu cần)
        private uint ConvertToUnixTimestamp(DateOnly? date)
        {
            if (date == null)
                return 0;
            // Chuyển DateOnly thành DateTime (giả sử thời gian là 00:00:00)
            DateTime dt = date.Value.ToDateTime(new TimeOnly(0, 0));
            return (uint)((DateTimeOffset)dt).ToUnixTimeSeconds();
        }
        [HttpGet]
        public IActionResult AddNhanVien()
        {
            ViewData["IdbangCap"] = new SelectList(_context.Bangcaps.ToList(), "Id", "TenBc");
            ViewData["IdchucVu"] = new SelectList(_context.Chucvus.ToList(), "Id", "TenCv");
            ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons.ToList(), "Id", "TenCm");
            ViewData["IddanToc"] = new SelectList(_context.Dantocs.ToList(), "Id", "TenDt");
            ViewData["IdtrangThai"] = new SelectList(_context.Trangthais.ToList(), "Id", "TrangThai1");
            ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs.ToList(), "Id", "GioiTinh1");
            ViewData["IdphongBan"] = new SelectList(_context.Phongbans.ToList(), "Id", "TenPb");
            ViewData["IdquocTich"] = new SelectList(_context.Quoctiches.ToList(), "Id", "TenQt");
            ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos.ToList(), "Id", "TenTg");
            ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos.ToList(), "Id", "TenTd");
            GetData();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddNhanVien(Nhanvien model, IFormFile hinhAnhFile)
        {

            try
            {
                // Bước 1: Xử lý upload hình ảnh nếu có
                if (hinhAnhFile != null)
                {
                    string uploadedFileName = Upload(hinhAnhFile);
                    if (!string.IsNullOrEmpty(uploadedFileName))
                    {
                        model.HinhAnh = uploadedFileName; // Gán tên file vào model
                    }
                    else
                    {
                        throw new Exception("Upload hình ảnh thất bại.");
                    }
                }
                // Bước 1: Lưu thông tin nhân viên vào CSDL nội bộ
                _context.Nhanviens.Add(model);
                await _context.SaveChangesAsync();

                // Bước 2: Ghi dữ liệu lên blockchain
                var privateKey = "39db4db3b9b38f3e7bcc98b2fc490a005411bf246c8292a857b79a1271a51ab4"; // Thay bằng private key thực tế, cần bảo mật
                var account = new Nethereum.Web3.Accounts.Account(privateKey);
                var web3 = new Web3(account, _ethereumUrl);

                // Lấy đối tượng hợp đồng
                var contract = web3.Eth.GetContract(_contractAbi, _contractAddress);
                var addNhanVienFunction = contract.GetFunction("addNhanVien");

                // Đóng gói thông tin theo các nhóm
                var personal = new object[]
                {
            model.Id,
            model.MaNv ?? "",
            model.HoTen,
            ConvertToUnixTimestamp(model.NgaySinh),
            model.NoiSinh ?? ""
                };

                var contact = new object[]
                {
            model.DienThoaiNv ?? "",
            model.Email ?? "",
            model.NguyenQuan ?? "",
            model.HoKhau ?? "",
            model.ThuongTru ?? "",
            model.TamTru ?? ""
                };

                var identity = new object[]
                {
            model.Cccd ?? "",
            ConvertToUnixTimestamp(model.NgayCap),
            model.NoiCap ?? "",
            model.HinhAnh ?? "",
            model.LuongCoBan ?? 0,
            model.IdtrangThai,
            model.IdgioiTinh,
            model.IdtrinhDo,
            model.IddanToc,
            model.IdphongBan,
            model.IdchucVu,
            model.IdbangCap,
            model.IdchuyenMon,
            model.IdquocTich,
            model.IdtonGiao
                };

                var functionParams = new object[] { new object[] { personal, contact, identity } };

                // Gửi giao dịch lên blockchain
                var transactionReceipt = await addNhanVienFunction.SendTransactionAndWaitForReceiptAsync(
                    from: account.Address,
                    gas: new HexBigInteger(3000000),
                    value: new HexBigInteger(0),
                    functionInput: functionParams
                );

                // Kiểm tra trạng thái giao dịch
                if (transactionReceipt.Status.Value == 1)
                {
                    TempData["SuccessMessage"] = $"Thêm nhân viên thành công. TxHash: {transactionReceipt.TransactionHash}";
                }
                else
                {
                    // Nếu blockchain thất bại, có thể xóa dữ liệu vừa thêm trong CSDL để giữ nhất quán
                    _context.Nhanviens.Remove(model);
                    await _context.SaveChangesAsync();
                    TempData["ErrorMessage"] = "Ghi dữ liệu lên blockchain thất bại. Dữ liệu đã được hủy trong CSDL.";
                }
            }
            catch (Exception ex)
            {
                // Nếu có lỗi, xóa dữ liệu đã thêm trong CSDL (nếu đã thêm)
                if (_context.Nhanviens.Any(nv => nv.Id == model.Id))
                {
                    _context.Nhanviens.Remove(model);
                    await _context.SaveChangesAsync();
                }
                TempData["ErrorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
            }

            return RedirectToAction("XemDanhSachNV");
        }
        public string? Upload(IFormFile file)
        {
            string? uploadFileName = null;
            if (file != null)
            {

                uploadFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                var path = $"wwwroot\\images\\anhthe\\{uploadFileName}";
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

            }
            return uploadFileName;
        }
        [HttpGet]
        public IActionResult EditNhanVien(int id)
        {
            // Lấy thông tin nhân viên từ CSDL dựa trên ID
            var nhanVien = _context.Nhanviens.Find(id);
            if (nhanVien == null)
            {
                return NotFound();
            }

            // Load dữ liệu cho các dropdown giống như AddNhanVien
            ViewData["IdbangCap"] = new SelectList(_context.Bangcaps.ToList(), "Id", "TenBc", nhanVien.IdbangCap);
            ViewData["IdchucVu"] = new SelectList(_context.Chucvus.ToList(), "Id", "TenCv", nhanVien.IdchucVu);
            ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons.ToList(), "Id", "TenCm", nhanVien.IdchuyenMon);
            ViewData["IddanToc"] = new SelectList(_context.Dantocs.ToList(), "Id", "TenDt", nhanVien.IddanToc);
            ViewData["IdtrangThai"] = new SelectList(_context.Trangthais.ToList(), "Id", "TrangThai1", nhanVien.IdtrangThai);
            ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs.ToList(), "Id", "GioiTinh1", nhanVien.IdgioiTinh);
            ViewData["IdphongBan"] = new SelectList(_context.Phongbans.ToList(), "Id", "TenPb", nhanVien.IdphongBan);
            ViewData["IdquocTich"] = new SelectList(_context.Quoctiches.ToList(), "Id", "TenQt", nhanVien.IdquocTich);
            ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos.ToList(), "Id", "TenTg", nhanVien.IdtonGiao);
            ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos.ToList(), "Id", "TenTd", nhanVien.IdtrinhDo);
            GetData();

            return View(nhanVien);
        }
        [HttpPost]
        public async Task<IActionResult> EditNhanVien(Nhanvien model, IFormFile hinhAnhFile)
        {
            try
            {
                // Bước 1: Tìm nhân viên hiện tại trong CSDL
                var existingNhanVien = _context.Nhanviens.Find(model.Id);
                if (existingNhanVien == null)
                {
                    return NotFound();
                }

                // Bước 2: Xử lý upload hình ảnh mới nếu có
                if (hinhAnhFile != null)
                {
                    string uploadedFileName = Upload(hinhAnhFile);
                    if (!string.IsNullOrEmpty(uploadedFileName))
                    {
                        // Xóa hình ảnh cũ nếu có (tùy chọn)
                        if (!string.IsNullOrEmpty(existingNhanVien.HinhAnh))
                        {
                            var oldImagePath = Path.Combine("wwwroot", "images", "anhthe", existingNhanVien.HinhAnh);
                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }
                        model.HinhAnh = uploadedFileName; // Cập nhật tên file mới
                    }
                    else
                    {
                        throw new Exception("Upload hình ảnh thất bại.");
                    }
                }
                else
                {
                    // Giữ nguyên hình ảnh cũ nếu không upload file mới
                    model.HinhAnh = existingNhanVien.HinhAnh;
                }

                // Bước 3: Cập nhật thông tin trong CSDL
                _context.Entry(existingNhanVien).CurrentValues.SetValues(model);
                await _context.SaveChangesAsync();

                // Bước 4: Ghi dữ liệu lên blockchain
                var privateKey = "39db4db3b9b38f3e7bcc98b2fc490a005411bf246c8292a857b79a1271a51ab4"; // Cần bảo mật
                var account = new Nethereum.Web3.Accounts.Account(privateKey);
                var web3 = new Web3(account, _ethereumUrl);

                var contract = web3.Eth.GetContract(_contractAbi, _contractAddress);
                var updateNhanVienFunction = contract.GetFunction("updateNhanVien"); // Giả sử hợp đồng có hàm này

                // Đóng gói thông tin theo các nhóm
                var personal = new object[]
                {
            model.Id,
            model.MaNv ?? "",
            model.HoTen,
            ConvertToUnixTimestamp(model.NgaySinh),
            model.NoiSinh ?? ""
                };

                var contact = new object[]
                {
            model.DienThoaiNv ?? "",
            model.Email ?? "",
            model.NguyenQuan ?? "",
            model.HoKhau ?? "",
            model.ThuongTru ?? "",
            model.TamTru ?? ""
                };

                var identity = new object[]
                {
            model.Cccd ?? "",
            ConvertToUnixTimestamp(model.NgayCap),
            model.NoiCap ?? "",
            model.HinhAnh ?? "",
            model.LuongCoBan ?? 0,
            model.IdtrangThai,
            model.IdgioiTinh,
            model.IdtrinhDo,
            model.IddanToc,
            model.IdphongBan,
            model.IdchucVu,
            model.IdbangCap,
            model.IdchuyenMon,
            model.IdquocTich,
            model.IdtonGiao
                };

                var functionParams = new object[] { new object[] { personal, contact, identity } };

                // Gửi giao dịch lên blockchain
                var transactionReceipt = await updateNhanVienFunction.SendTransactionAndWaitForReceiptAsync(
                    from: account.Address,
                    gas: new HexBigInteger(3000000),
                    value: new HexBigInteger(0),
                    functionInput: functionParams
                );

                // Kiểm tra trạng thái giao dịch
                if (transactionReceipt.Status.Value == 1)
                {
                    TempData["SuccessMessage"] = $"Cập nhật nhân viên thành công. TxHash: {transactionReceipt.TransactionHash}";
                }
                else
                {
                    // Nếu blockchain thất bại, rollback CSDL về trạng thái ban đầu (tùy chọn)
                    _context.Entry(existingNhanVien).Reload();
                    await _context.SaveChangesAsync();
                    TempData["ErrorMessage"] = "Ghi dữ liệu lên blockchain thất bại. Dữ liệu trong CSDL đã được khôi phục.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
            }

            return RedirectToAction("XemDanhSachNV");
        }
        [HttpPost]
        public async Task<IActionResult> DeleteNhanVien(int id)
        {
            try
            {
                // Xóa trong CSDL
                var nhanVien = _context.Nhanviens.Find(id);
                if (nhanVien == null)
                {
                    return NotFound();
                }
                _context.Nhanviens.Remove(nhanVien);
                await _context.SaveChangesAsync();

                // Xóa trên blockchain
                var privateKey = "39db4db3b9b38f3e7bcc98b2fc490a005411bf246c8292a857b79a1271a51ab4";
                var account = new Nethereum.Web3.Accounts.Account(privateKey);
                var web3 = new Web3(account, _ethereumUrl);

                var contract = web3.Eth.GetContract(_contractAbi, _contractAddress);
                var deleteNhanVienFunction = contract.GetFunction("deleteNhanVien");

                var transactionReceipt = await deleteNhanVienFunction.SendTransactionAndWaitForReceiptAsync(
                    from: account.Address,
                    gas: new HexBigInteger(200000),
                    value: new HexBigInteger(0),
                    functionInput: new object[] { id }
                );

                if (transactionReceipt.Status.Value == 1)
                {
                    TempData["SuccessMessage"] = $"Xóa nhân viên thành công. TxHash: {transactionReceipt.TransactionHash}";
                }
                else
                {
                    // Rollback CSDL nếu blockchain thất bại
                    _context.Nhanviens.Add(nhanVien);
                    await _context.SaveChangesAsync();
                    TempData["ErrorMessage"] = "Xóa trên blockchain thất bại. Dữ liệu đã được khôi phục trong CSDL.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
            }

            return RedirectToAction("XemDanhSachNV");
        }
        [HttpGet]
        public IActionResult AddHopDong()
        {
            ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens.ToList(), "Id", "HoTen");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddHopDong(Hopdonglaodong model)
        {
            try
            {
                // Lưu vào CSDL
                _context.Hopdonglaodongs.Add(model);
                await _context.SaveChangesAsync();

                // Ghi lên blockchain
                var privateKey = "39db4db3b9b38f3e7bcc98b2fc490a005411bf246c8292a857b79a1271a51ab4"; // Cần bảo mật
                var account = new Nethereum.Web3.Accounts.Account(privateKey);
                var web3 = new Web3(account, _ethereumUrl);

                var contract = web3.Eth.GetContract(_contractAbi, _contractAddress);
                var addHopDongFunction = contract.GetFunction("addHopDong");

                var hopDongData = new object[]
                {
            model.Id,
            model.MaHd ?? "",
            ConvertToUnixTimestamp(model.NgayVaoLam),
            ConvertToUnixTimestamp(model.NgayKetThuc),
            (uint)(model.LuongCb ?? 0),
            ConvertToUnixTimestamp(model.NgayTao.HasValue ? DateOnly.FromDateTime(model.NgayTao.Value) : null),
            (uint)(model.TrangThai ?? 0),
            (uint)model.IdnhanVien
                };

                var transactionReceipt = await addHopDongFunction.SendTransactionAndWaitForReceiptAsync(
                    from: account.Address,
                    gas: new HexBigInteger(3000000),
                    value: new HexBigInteger(0),
                    functionInput: new object[] { hopDongData }
                );

                if (transactionReceipt.Status.Value == 1)
                {
                    TempData["SuccessMessage"] = $"Thêm hợp đồng thành công. TxHash: {transactionReceipt.TransactionHash}";
                }
                else
                {
                    _context.Hopdonglaodongs.Remove(model);
                    await _context.SaveChangesAsync();
                    TempData["ErrorMessage"] = "Ghi lên blockchain thất bại. Dữ liệu đã được hủy.";
                }
            }
            catch (Exception ex)
            {
                if (_context.Hopdonglaodongs.Any(hd => hd.Id == model.Id))
                {
                    _context.Hopdonglaodongs.Remove(model);
                    await _context.SaveChangesAsync();
                }
                TempData["ErrorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
            }

            return RedirectToAction("XemDanhSachHopDong"); // Giả sử có action này
        }
        [HttpGet]
        public IActionResult EditHopDong(int id)
        {
            var hopDong = _context.Hopdonglaodongs.Find(id);
            if (hopDong == null)
            {
                return NotFound();
            }
            ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens.ToList(), "Id", "HoTen", hopDong.IdnhanVien);
            return View(hopDong);
        }

        [HttpPost]
        public async Task<IActionResult> EditHopDong(Hopdonglaodong model)
        {
            try
            {
                var existingHopDong = _context.Hopdonglaodongs.Find(model.Id);
                if (existingHopDong == null)
                {
                    return NotFound();
                }

                _context.Entry(existingHopDong).CurrentValues.SetValues(model);
                await _context.SaveChangesAsync();

                var privateKey = "39db4db3b9b38f3e7bcc98b2fc490a005411bf246c8292a857b79a1271a51ab4";
                var account = new Nethereum.Web3.Accounts.Account(privateKey);
                var web3 = new Web3(account, _ethereumUrl);

                var contract = web3.Eth.GetContract(_contractAbi, _contractAddress);
                var updateHopDongFunction = contract.GetFunction("updateHopDong");

                var hopDongData = new object[]
                {
            model.Id,
            model.MaHd ?? "",
            ConvertToUnixTimestamp(model.NgayVaoLam),
            ConvertToUnixTimestamp(model.NgayKetThuc),
            (uint)(model.LuongCb ?? 0),
            ConvertToUnixTimestamp(model.NgayTao.HasValue ? DateOnly.FromDateTime(model.NgayTao.Value) : null),
            (uint)(model.TrangThai ?? 0),
            (uint)model.IdnhanVien
                };

                var transactionReceipt = await updateHopDongFunction.SendTransactionAndWaitForReceiptAsync(
                    from: account.Address,
                    gas: new HexBigInteger(3000000),
                    value: new HexBigInteger(0),
                    functionInput: new object[] { model.Id, hopDongData }
                );

                if (transactionReceipt.Status.Value == 1)
                {
                    TempData["SuccessMessage"] = $"Cập nhật hợp đồng thành công. TxHash: {transactionReceipt.TransactionHash}";
                }
                else
                {
                    _context.Entry(existingHopDong).Reload();
                    await _context.SaveChangesAsync();
                    TempData["ErrorMessage"] = "Ghi lên blockchain thất bại. Dữ liệu đã được khôi phục.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
            }

            return RedirectToAction("XemDanhSachHopDong");
        }
        //[HttpGet]
        //public IActionResult AddNguoiDung()
        //{
        //    ViewData["Idquyen"] = new SelectList(_context.Quyens.ToList(), "Id", "TenQuyen");
        //    ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens.ToList(), "Id", "HoTen");
        //    GetData();
        //    return View();
        //}

        //[HttpPost]
        //public async Task<IActionResult> AddNguoiDung(Nguoidung model)
        //{
        //    //if (!ModelState.IsValid)
        //    //{
        //    //    ViewData["Idqu Ascending = true;

        //    //    ViewData["Idquyen"] = new SelectList(_context.Quyens.ToList(), "Id", "TenQuyen");
        //    //    ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens.ToList(), "Id", "HoTen");
        //    //    GetData();
        //    //    return View(model);
        //    //}

        //    try
        //    {
        //        // Lưu vào CSDL
        //        _context.Nguoidungs.Add(model);
        //        await _context.SaveChangesAsync();

        //        // Ghi lên blockchain
        //        var privateKey = "394377452cbcf4c540251ee6c761c9856d8e8092df8a320cb797e3263d3e510a"; // Cần bảo mật
        //        var account = new Nethereum.Web3.Accounts.Account(privateKey);
        //        var web3 = new Web3(account, _ethereumUrl);

        //        var contract = web3.Eth.GetContract(_contractAbi, _contractAddress);
        //        var addNguoiDungFunction = contract.GetFunction("addNguoiDung");

        //        var nguoiDungData = new object[]
        //        {
        //    model.Id,
        //    model.TenDn ?? "",
        //    model.MatKhau ?? "", // Nên hash mật khẩu trước khi lưu
        //    ConvertToUnixTimestamp(model.NgayTao.HasValue ? DateOnly.FromDateTime(model.NgayTao.Value) : null),
        //    (uint)model.Idquyen,
        //    (uint)(model.IdnhanVien ?? 0) // 0 nếu null
        //        };

        //        var transactionReceipt = await addNguoiDungFunction.SendTransactionAndWaitForReceiptAsync(
        //            from: account.Address,
        //            gas: new HexBigInteger(3000000),
        //            value: new HexBigInteger(0),
        //            functionInput: new object[] { nguoiDungData }
        //        );

        //        if (transactionReceipt.Status.Value == 1)
        //        {
        //            TempData["SuccessMessage"] = $"Thêm người dùng thành công. TxHash: {transactionReceipt.TransactionHash}";
        //        }
        //        else
        //        {
        //            _context.Nguoidungs.Remove(model);
        //            await _context.SaveChangesAsync();
        //            TempData["ErrorMessage"] = "Ghi lên blockchain thất bại. Dữ liệu đã được hủy.";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        if (_context.Nguoidungs.Any(nd => nd.Id == model.Id))
        //        {
        //            _context.Nguoidungs.Remove(model);
        //            await _context.SaveChangesAsync();
        //        }
        //        TempData["ErrorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
        //    }

        //    return RedirectToAction("XemDanhSachNguoiDung"); // Giả sử có action này
        //}
        //[HttpGet]
        //public IActionResult EditNguoiDung(int id)
        //{
        //    var nguoiDung = _context.Nguoidungs.Find(id);
        //    if (nguoiDung == null)
        //    {
        //        return NotFound();
        //    }
        //    ViewData["Idquyen"] = new SelectList(_context.Quyens.ToList(), "Id", "TenQuyen", nguoiDung.Idquyen);
        //    ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens.ToList(), "Id", "HoTen", nguoiDung.IdnhanVien);
        //    GetData();
        //    return View(nguoiDung);
        //}

        //[HttpPost]
        //public async Task<IActionResult> EditNguoiDung(Nguoidung model)
        //{
        //    //if (!ModelState.IsValid)
        //    //{
        //    //    ViewData["Idquyen"] = new SelectList(_context.Quyens.ToList(), "Id", "TenQuyen", model.Idquyen);
        //    //    ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens.ToList(), "Id", "HoTen", model.IdnhanVien);
        //    //    return View(model);
        //    //}

        //    try
        //    {
        //        var existingNguoiDung = _context.Nguoidungs.Find(model.Id);
        //        if (existingNguoiDung == null)
        //        {
        //            return NotFound();
        //        }

        //        _context.Entry(existingNguoiDung).CurrentValues.SetValues(model);
        //        await _context.SaveChangesAsync();

        //        var privateKey = "394377452cbcf4c540251ee6c761c9856d8e8092df8a320cb797e3263d3e510a";
        //        var account = new Nethereum.Web3.Accounts.Account(privateKey);
        //        var web3 = new Web3(account, _ethereumUrl);

        //        var contract = web3.Eth.GetContract(_contractAbi, _contractAddress);
        //        var updateNguoiDungFunction = contract.GetFunction("updateNguoiDung");

        //        var nguoiDungData = new object[]
        //        {
        //    model.Id,
        //    model.TenDn ?? "",
        //    model.MatKhau ?? "",
        //    ConvertToUnixTimestamp(model.NgayTao.HasValue ? DateOnly.FromDateTime(model.NgayTao.Value) : null),
        //    (uint)model.Idquyen,
        //    (uint)(model.IdnhanVien ?? 0)
        //        };

        //        var transactionReceipt = await updateNguoiDungFunction.SendTransactionAndWaitForReceiptAsync(
        //            from: account.Address,
        //            gas: new HexBigInteger(3000000),
        //            value: new HexBigInteger(0),
        //            functionInput: new object[] { model.Id, nguoiDungData }
        //        );

        //        if (transactionReceipt.Status.Value == 1)
        //        {
        //            TempData["SuccessMessage"] = $"Cập nhật người dùng thành công. TxHash: {transactionReceipt.TransactionHash}";
        //        }
        //        else
        //        {
        //            _context.Entry(existingNguoiDung).Reload();
        //            await _context.SaveChangesAsync();
        //            TempData["ErrorMessage"] = "Ghi lên blockchain thất bại. Dữ liệu đã được khôi phục.";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["ErrorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
        //    }

        //    return RedirectToAction("XemDanhSachNguoiDung");
        //}
        //[HttpPost]
        //public async Task<IActionResult> DeleteNguoiDung(int id)
        //{
        //    try
        //    {
        //        var nguoiDung = _context.Nguoidungs.Find(id);
        //        if (nguoiDung == null)
        //        {
        //            return NotFound();
        //        }

        //        _context.Nguoidungs.Remove(nguoiDung);
        //        await _context.SaveChangesAsync();

        //        var privateKey = "394377452cbcf4c540251ee6c761c9856d8e8092df8a320cb797e3263d3e510a";
        //        var account = new Nethereum.Web3.Accounts.Account(privateKey);
        //        var web3 = new Web3(account, _ethereumUrl);

        //        var contract = web3.Eth.GetContract(_contractAbi, _contractAddress);
        //        var deleteNguoiDungFunction = contract.GetFunction("deleteNguoiDung");

        //        var transactionReceipt = await deleteNguoiDungFunction.SendTransactionAndWaitForReceiptAsync(
        //            from: account.Address,
        //            gas: new HexBigInteger(200000),
        //            value: new HexBigInteger(0),
        //            functionInput: new object[] { id }
        //        );

        //        if (transactionReceipt.Status.Value == 1)
        //        {
        //            TempData["SuccessMessage"] = $"Xóa người dùng thành công. TxHash: {transactionReceipt.TransactionHash}";
        //        }
        //        else
        //        {
        //            _context.Nguoidungs.Add(nguoiDung);
        //            await _context.SaveChangesAsync();
        //            TempData["ErrorMessage"] = "Xóa trên blockchain thất bại. Dữ liệu đã được khôi phục.";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["ErrorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
        //    }

        //    return RedirectToAction("XemDanhSachNguoiDung");
        //}
        [HttpGet]
        public IActionResult TinhLuong(int idNhanVien, int thang, int nam)
        {
            // Kiểm tra tham số đầu vào
            if (idNhanVien <= 0 || thang < 1 || thang > 12 || nam < 2000)
            {
                return BadRequest("Thông tin đầu vào không hợp lệ.");
            }

            // Lấy thông tin nhân viên
            var nhanVien = _context.Nhanviens.FirstOrDefault(n => n.Id == idNhanVien);
            if (nhanVien == null)
            {
                return NotFound("Nhân viên không tồn tại.");
            }

            //// Kiểm tra xem lương tháng này đã được tính chưa
            //if (_context.Luongs.Any(l => l.IdnhanVien == idNhanVien && l.Thang == thang && l.Nam == nam))
            //{
            //    return BadRequest("Lương tháng này đã được tính.");
            //}

            var model = new TinhLuongViewModel
            {
                IdNhanVien = idNhanVien,
                Thang = thang,
                Nam = nam,
                NgayChi = DateTime.Now,
                LuongCoBan = nhanVien.LuongCoBan ?? 10000000,
                DanhSachKhenThuong = _context.Khenthuongs
                    .Select(k => new LuongKhenThuongViewModel
                    {
                        IdKhenThuong = k.Id,
                        TenKhenThuong = k.LyDo,
                        SoTien = k.SoTienMacDinh ?? 0,
                        IsSelected = false
                    }).ToList(),
                DanhSachPhuCap = _context.Phucaps
                    .Select(p => new LuongPhuCapViewModel
                    {
                        IdPhuCap = p.Id,
                        TenPhuCap = p.LyDo,
                        SoTien = p.SoTienMacDinh ?? 0,
                        IsSelected = false
                    }).ToList(),
                DanhSachKhoanTru = _context.Khoantrus
                    .Select(k => new LuongKhoanTruViewModel
                    {
                        IdKhoanTru = k.Id,
                        TenKhoanTru = k.LyDo,
                        SoTien = k.SoTienMacDinh ?? 0,
                        IsSelected = false
                    }).ToList()
            };

            GetData();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> TinhLuong(TinhLuongViewModel input)
        {
            //if (!ModelState.IsValid || input == null)
            //{
            //    return BadRequest("Dữ liệu đầu vào không hợp lệ");
            //}

            // Cập nhật SelectedIds
            input.SelectedKhenThuongIds = input.DanhSachKhenThuong
                .Where(k => k.IsSelected)
                .Select(k => k.IdKhenThuong)
                .ToArray() ?? Array.Empty<int>();

            input.SelectedPhuCapIds = input.DanhSachPhuCap
                .Where(p => p.IsSelected)
                .Select(p => p.IdPhuCap)
                .ToArray() ?? Array.Empty<int>();

            input.SelectedKhoanTruIds = input.DanhSachKhoanTru
                .Where(k => k.IsSelected)
                .Select(k => k.IdKhoanTru)
                .ToArray() ?? Array.Empty<int>();

            var nhanVien = await _context.Nhanviens.FirstOrDefaultAsync(n => n.Id == input.IdNhanVien);
            if (nhanVien == null)
            {
                return NotFound("Nhân viên không tồn tại");
            }

            // Tính số ngày chấm công và ngày phải làm việc
            var soNgayChamCong = await _context.Diemdanhs
                .CountAsync(d => d.IdnhanVien == input.IdNhanVien
                    && d.TglamViec.HasValue
                    && d.TglamViec.Value.Month == input.Thang
                    && d.TglamViec.Value.Year == input.Nam);

            int soNgayPhaiLamViec = GetWorkingDaysInMonth(input.Nam, input.Thang);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Chuẩn bị dữ liệu cho blockchain
                var khenThuongAmounts = input.DanhSachKhenThuong
                    .Where(k => input.SelectedKhenThuongIds.Contains(k.IdKhenThuong))
                    .Select(k => (uint)k.SoTien)
                    .ToArray();

                var phuCapAmounts = input.DanhSachPhuCap
                    .Where(p => input.SelectedPhuCapIds.Contains(p.IdPhuCap))
                    .Select(p => (uint)p.SoTien)
                    .ToArray();

                var khoanTruAmounts = input.DanhSachKhoanTru
                    .Where(k => input.SelectedKhoanTruIds.Contains(k.IdKhoanTru))
                    .Select(k => (uint)k.SoTien)
                    .ToArray();

                var luongInput = new LuongInput
                {
                    khenThuongAmounts = khenThuongAmounts,
                    phuCapAmounts = phuCapAmounts,
                    khoanTruAmounts = khoanTruAmounts
                };

                // Giao dịch blockchain
                var privateKey = "39db4db3b9b38f3e7bcc98b2fc490a005411bf246c8292a857b79a1271a51ab4";
                var account = new Nethereum.Web3.Accounts.Account(privateKey);
                var web3 = new Web3(account, _ethereumUrl);
                var contract = web3.Eth.GetContract(_contractAbi, _contractAddress);
                var tinhLuongFunction = contract.GetFunction("tinhLuong");

                var transactionReceipt = await tinhLuongFunction.SendTransactionAndWaitForReceiptAsync(
                    from: account.Address,
                    gas: new HexBigInteger(3000000),
                    value: new HexBigInteger(0),
                    functionInput: new object[]
                    {
                input.IdNhanVien.ToString(),
                input.Thang.ToString(),
                input.Nam.ToString(),
                soNgayChamCong.ToString(),
                soNgayPhaiLamViec.ToString(),
                luongInput
                    }
                );

                // Tính tổng thu nhập
                double tongThuNhap = (double)((nhanVien.LuongCoBan ?? 10000000) * soNgayChamCong / soNgayPhaiLamViec)
                                   + khenThuongAmounts.Sum(x => (double)x)
                                   + phuCapAmounts.Sum(x => (double)x)
                                   - khoanTruAmounts.Sum(x => (double)x);

                // Lưu vào bảng Luong
                var luong = new Luong
                {
                    IdnhanVien = input.IdNhanVien,
                    Thang = input.Thang,
                    Nam = input.Nam,
                    TongThuNhap = tongThuNhap,
                    NgayChi = input.NgayChi,
                    TrangThai = 0 // 0: Chưa chi trả
                };

                _context.Luongs.Add(luong);
                await _context.SaveChangesAsync(); // Lưu trước để có Id của Luong

                // Lưu chi tiết khen thưởng
                var luongKhenThuongs = input.DanhSachKhenThuong
                    .Where(k => input.SelectedKhenThuongIds.Contains(k.IdKhenThuong))
                    .Select(k => new LuongKhenthuong
                    {
                        Idluong = luong.Id,
                        IdkhenThuong = k.IdKhenThuong,
                        SoTien = k.SoTien
                    }).ToList();

                // Lưu chi tiết phụ cấp
                var luongPhuCaps = input.DanhSachPhuCap
                    .Where(p => input.SelectedPhuCapIds.Contains(p.IdPhuCap))
                    .Select(p => new LuongPhucap
                    {
                        Idluong = luong.Id,
                        IdtenPhuCap = p.IdPhuCap,
                        SoTien = p.SoTien
                    }).ToList();

                // Lưu chi tiết khoản trừ
                var luongKhoanTrus = input.DanhSachKhoanTru
                    .Where(k => input.SelectedKhoanTruIds.Contains(k.IdKhoanTru))
                    .Select(k => new LuongKhoantru
                    {
                        Idluong = luong.Id,
                        IdkhoanTru = k.IdKhoanTru,
                        SoTien = k.SoTien
                    }).ToList();

                // Chuẩn bị thông báo và lưu vào Magiaodich
                string successMessage = $"Tính lương thành công - {transactionReceipt.TransactionHash}";
                var giaoDich = new Magiaodich
                {
                    MaGd = successMessage, // Lưu cả cụm "Tính lương thành công + mã giao dịch"
                    IdnhanVien = input.IdNhanVien
                };

                _context.LuongKhenthuongs.AddRange(luongKhenThuongs);
                _context.LuongPhucaps.AddRange(luongPhuCaps);
                _context.LuongKhoantrus.AddRange(luongKhoanTrus);
                _context.Magiaodiches.Add(giaoDich);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Chuẩn bị dữ liệu cho view KetQuaTinhLuong
                var resultModel = new LuongViewModel
                {
                    IdNhanVien = input.IdNhanVien,
                    MaNhanVien = nhanVien.MaNv, // Giả định Nhanvien có trường MaNhanVien
                    TenNhanVien = nhanVien.HoTen, // Giả định Nhanvien có trường TenNhanVien
                    Thang = input.Thang,
                    Nam = input.Nam,
                    LuongCoBan = nhanVien.LuongCoBan ?? 10000000,
                    TongThuNhap = tongThuNhap,
                    DanhSachKhenThuong = input.DanhSachKhenThuong.Where(k => input.SelectedKhenThuongIds.Contains(k.IdKhenThuong)).ToList(),
                    DanhSachPhuCap = input.DanhSachPhuCap.Where(p => input.SelectedPhuCapIds.Contains(p.IdPhuCap)).ToList(),
                    DanhSachKhoanTru = input.DanhSachKhoanTru.Where(k => input.SelectedKhoanTruIds.Contains(k.IdKhoanTru)).ToList()
                };

                ViewBag.soNgayChamCong = soNgayChamCong;
                ViewBag.soNgayPhaiLamViec = soNgayPhaiLamViec;
                TempData["SuccessMessage"] = successMessage; // Hiển thị thông báo trên view

                GetData();
                return View("KetQuaTinhLuong", resultModel);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Json(new
                {
                    success = false,
                    error = $"Đã xảy ra lỗi: {ex.Message}"
                });
            }
        }

        public class LuongInput
        {
            public uint[] khenThuongAmounts { get; set; }
            public uint[] phuCapAmounts { get; set; }
            public uint[] khoanTruAmounts { get; set; }
        }


        // GET: ChamCongNV
        public IActionResult ChamCongNV(int? employeeId = null, string month = null)
        {
            try
            {
                int selectedEmployeeId = employeeId ?? 0;
                var currentMonth = string.IsNullOrEmpty(month)
                    ? new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1)
                    : DateOnly.Parse($"{month}-01");

                var model = new ChamCongViewModel
                {
                    EmployeeId = selectedEmployeeId,
                    Month = currentMonth,
                    Dates = new List<DateOnly>()
                };

                ViewBag.tennhanvienss = _context.Nhanviens
                    .Select(nv => new SelectListItem
                    {
                        Value = nv.Id.ToString(),
                        Text = nv.HoTen,
                        Selected = nv.Id == selectedEmployeeId
                    })
                    .ToList();

                if (selectedEmployeeId > 0)
                {
                    model.Dates = _context.Diemdanhs
                        .Where(dd => dd.IdnhanVien == selectedEmployeeId &&
                                     dd.TglamViec.Value.Month == currentMonth.Month &&
                                     dd.TglamViec.Value.Year == currentMonth.Year)
                        .Select(dd => dd.TglamViec.Value)
                        .ToList();

                    ViewBag.ApprovedLeaveDates = _context.Nghipheps
                        .Where(np => np.IdnhanVien == selectedEmployeeId &&
                                     np.TinhTrang == 2 &&
                                     np.NgayNghi.Value.Month == currentMonth.Month &&
                                     np.NgayNghi.Value.Year == currentMonth.Year)
                        .Select(np => np.NgayNghi.Value)
                        .ToList();
                }
                else
                {
                    ViewBag.ApprovedLeaveDates = new List<DateOnly>();
                }

                GetData();
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Lỗi khi tải dữ liệu chấm công: {ex.Message}";
                GetData();
                return View(new ChamCongViewModel());
            }
        }

        // POST: ChamCongNV
        [HttpPost]
        public async Task<IActionResult> ChamCongNV(ChamCongViewModel model, string month, string actionType = null)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                int selectedEmployeeId = model.EmployeeId;

                ViewBag.tennhanvienss = _context.Nhanviens
                    .Select(nv => new SelectListItem
                    {
                        Value = nv.Id.ToString(),
                        Text = nv.HoTen,
                        Selected = nv.Id == selectedEmployeeId
                    })
                    .ToList();

                if (!string.IsNullOrEmpty(month))
                {
                    model.Month = DateOnly.Parse($"{month}-01");
                }

                if (model.Month == default)
                {
                    ViewBag.ErrorMessage = "Vui lòng chọn tháng.";
                    GetData();
                    await transaction.RollbackAsync();
                    return View(model);
                }

                var approvedLeaveDates = await _context.Nghipheps
                    .Where(np => np.IdnhanVien == model.EmployeeId &&
                                 np.TinhTrang == 2 &&
                                 np.NgayNghi.Value.Month == model.Month.Month &&
                                 np.NgayNghi.Value.Year == model.Month.Year)
                    .Select(np => np.NgayNghi.Value)
                    .ToListAsync();
                ViewBag.ApprovedLeaveDates = approvedLeaveDates;

                var existingAttendance = await _context.Diemdanhs
                    .Where(dd => dd.IdnhanVien == model.EmployeeId &&
                                 dd.TglamViec.Value.Month == model.Month.Month &&
                                 dd.TglamViec.Value.Year == model.Month.Year)
                    .Select(dd => dd.TglamViec.Value)
                    .ToListAsync();

                Debug.WriteLine($"Dates từ form: {string.Join(", ", model.Dates ?? new List<DateOnly>())}");
                Debug.WriteLine($"Existing attendance: {string.Join(", ", existingAttendance)}");
                Debug.WriteLine($"ActionType: {actionType}");

                var datesFromForm = model.Dates != null ? new List<DateOnly>(model.Dates) : new List<DateOnly>();
                model.Dates = existingAttendance;

                if (actionType != "ChamCong")
                {
                    GetData();
                    await transaction.RollbackAsync();
                    return View(model);
                }

                var datesToAdd = datesFromForm.Except(existingAttendance).Except(approvedLeaveDates).Distinct().ToList();
                var datesToRemove = existingAttendance.Except(datesFromForm).Distinct().ToList();

                string transactionHash = null;

                if (datesToAdd.Any() || datesToRemove.Any())
                {
                    if (datesToRemove.Any())
                    {
                        foreach (var date in datesToRemove)
                        {
                            var timestamp = ToUnixTimestamp(date.ToDateTime(new TimeOnly(0, 0)));
                            var receipt = await _removeDiemdanhFunction.SendTransactionAndWaitForReceiptAsync(
                                from: _account.Address,
                                gas: new HexBigInteger(3000000),
                                value: new HexBigInteger(0),
                                functionInput: new object[] { model.EmployeeId, timestamp, model.Month.Month, model.Month.Year }
                            );
                            transactionHash = receipt.TransactionHash;

                            var recordsToRemove = await _context.Diemdanhs
                                .Where(dd => dd.IdnhanVien == model.EmployeeId &&
                                             dd.TglamViec.Value == date)
                                .ToListAsync();
                            _context.Diemdanhs.RemoveRange(recordsToRemove);

                            var giaoDich = new Magiaodich
                            {
                                MaGd = $"Xóa chấm công ngày {date:yyyy-MM-dd} thành công - {transactionHash}",
                                IdnhanVien = model.EmployeeId
                            };
                            _context.Magiaodiches.Add(giaoDich);
                        }
                    }

                    if (datesToAdd.Any())
                    {
                        foreach (var date in datesToAdd)
                        {
                            var timestamp = ToUnixTimestamp(date.ToDateTime(new TimeOnly(0, 0)));
                            var receipt = await _addDiemdanhFunction.SendTransactionAndWaitForReceiptAsync(
                                from: _account.Address,
                                gas: new HexBigInteger(3000000),
                                value: new HexBigInteger(0),
                                functionInput: new object[] { model.EmployeeId, timestamp, model.Month.Month, model.Month.Year }
                            );
                            transactionHash = receipt.TransactionHash;

                            var diemdanh = new Diemdanh
                            {
                                IdnhanVien = model.EmployeeId,
                                TglamViec = date,
                                NgayTao = DateTime.Now
                            };
                            await _context.Diemdanhs.AddAsync(diemdanh);

                            var giaoDich = new Magiaodich
                            {
                                MaGd = $"Thêm chấm công ngày {date:yyyy-MM-dd} thành công - {transactionHash}",
                                IdnhanVien = model.EmployeeId
                            };
                            _context.Magiaodiches.Add(giaoDich);
                        }
                    }

                    await _context.SaveChangesAsync();

                    ViewBag.SuccessMessage = datesToAdd.Any() && datesToRemove.Any()
                        ? $"Đã cập nhật chấm công: thêm và xóa ngày thành công - {transactionHash}"
                        : datesToAdd.Any()
                            ? $"Chấm công thành công - {transactionHash}"
                            : $"Đã xóa ngày chấm công thành công - {transactionHash}";
                }
                else
                {
                    ViewBag.Message = "Không có thay đổi nào trong chấm công.";
                }

                model.Dates = await _context.Diemdanhs
                    .Where(dd => dd.IdnhanVien == model.EmployeeId &&
                                 dd.TglamViec.Value.Month == model.Month.Month &&
                                 dd.TglamViec.Value.Year == model.Month.Year)
                    .Select(dd => dd.TglamViec.Value)
                    .ToListAsync();

                GetData();
                await transaction.CommitAsync();
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
                model.Dates = await _context.Diemdanhs
                    .Where(dd => dd.IdnhanVien == model.EmployeeId &&
                                 dd.TglamViec.Value.Month == model.Month.Month &&
                                 dd.TglamViec.Value.Year == model.Month.Year)
                    .Select(dd => dd.TglamViec.Value)
                    .ToListAsync();
                GetData();
                await transaction.RollbackAsync();
                return View(model);
            }
        }

        // POST: LuuChamCongDe
        [HttpPost]
        public async Task<IActionResult> LuuChamCongDe(ChamCongViewModel model, string month)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (!string.IsNullOrEmpty(month))
                {
                    model.Month = DateOnly.Parse($"{month}-01");
                }

                if (model.EmployeeId <= 0)
                {
                    ViewBag.ErrorMessage = "Vui lòng chọn nhân viên.";
                    GetData();
                    await transaction.RollbackAsync();
                    return View("ChamCongNV", model);
                }

                if (model.Month == default)
                {
                    ViewBag.ErrorMessage = "Vui lòng chọn tháng.";
                    GetData();
                    await transaction.RollbackAsync();
                    return View("ChamCongNV", model);
                }

                if (model.Dates == null || !model.Dates.Any())
                {
                    ViewBag.ErrorMessage = "Vui lòng chọn ít nhất một ngày chấm công.";
                    GetData();
                    await transaction.RollbackAsync();
                    return View("ChamCongNV", model);
                }

                if (model.Dates.Any(date => date.Month != model.Month.Month || date.Year != model.Month.Year))
                {
                    ViewBag.ErrorMessage = "Các ngày được chọn không thuộc tháng đã chọn.";
                    GetData();
                    await transaction.RollbackAsync();
                    return View("ChamCongNV", model);
                }

                var timestamps = model.Dates
                    .Distinct()
                    .Select(date => ToUnixTimestamp(date.ToDateTime(new TimeOnly(0, 0))))
                    .ToArray();

                var receipt = await _overwriteDiemdanhFunction.SendTransactionAndWaitForReceiptAsync(
                    from: _account.Address,
                    gas: new HexBigInteger(3000000),
                    value: new HexBigInteger(0),
                    functionInput: new object[] { model.EmployeeId, model.Month.Month, model.Month.Year, timestamps }
                );
                var transactionHash = receipt.TransactionHash;

                var oldAttendances = _context.Diemdanhs
                    .Where(dd => dd.IdnhanVien == model.EmployeeId &&
                                 dd.TglamViec.Value.Month == model.Month.Month &&
                                 dd.TglamViec.Value.Year == model.Month.Year);
                _context.Diemdanhs.RemoveRange(oldAttendances);

                var newAttendances = model.Dates
                    .Distinct()
                    .Select(date => new Diemdanh
                    {
                        IdnhanVien = model.EmployeeId,
                        TglamViec = date,
                        NgayTao = DateTime.Now
                    });

                await _context.Diemdanhs.AddRangeAsync(newAttendances);

                var giaoDich = new Magiaodich
                {
                    MaGd = $"Ghi đè chấm công tháng {model.Month:yyyy-MM} thành công - {transactionHash}",
                    IdnhanVien = model.EmployeeId
                };
                _context.Magiaodiches.Add(giaoDich);

                await _context.SaveChangesAsync();

                ViewBag.SuccessMessage = $"Chấm công đã được ghi đè thành công - {transactionHash}";

                model.Dates = _context.Diemdanhs
                    .Where(dd => dd.IdnhanVien == model.EmployeeId &&
                                 dd.TglamViec.Value.Month == model.Month.Month &&
                                 dd.TglamViec.Value.Year == model.Month.Year)
                    .Select(dd => dd.TglamViec.Value)
                    .ToList();

                ViewBag.ApprovedLeaveDates = await _context.Nghipheps
                    .Where(np => np.IdnhanVien == model.EmployeeId &&
                                 np.TinhTrang == 2 &&
                                 np.NgayNghi.Value.Month == model.Month.Month &&
                                 np.NgayNghi.Value.Year == model.Month.Year)
                    .Select(np => np.NgayNghi.Value)
                    .ToListAsync();

                GetData();
                await transaction.CommitAsync();
                return View("ChamCongNV", model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
                GetData();
                await transaction.RollbackAsync();
                return View("ChamCongNV", model);
            }
        }


        private uint ToUnixTimestamp(DateTime dateTime)
        {
            return (uint)(dateTime.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
        }









        // GET: Nguoidungs
        public async Task<IActionResult> XemMaGiaoDich(int page = 1, int pageSize = 10)
        {
            var applicationDbContext = _context.Magiaodiches.Include(n => n.IdnhanVienNavigation)
                .Skip((page - 1) * pageSize)  // Bỏ qua các trang trước
                .Take(pageSize);
            var totalItems = await _context.Magiaodiches.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            return View(await applicationDbContext.ToListAsync());
        }
        public async Task<IActionResult> TimKiemMGD(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Magiaodich> magiaodiches;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Magiaodiches
                .Include(n => n.IdnhanVienNavigation)
                .AsQueryable();

            ViewBag.tongsonghiphep = _context.Magiaodiches
                .Include(n => n.IdnhanVienNavigation)
                .Count();

            // Lọc theo từ khóa nếu có
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(p => p.MaGd.Contains(TuKhoa) || p.IdnhanVienNavigation.HoTen.Contains(TuKhoa));
                ViewBag.sotukhoa = await query.CountAsync();
            }


            // Tính tổng số bản ghi và phân trang
            totalItems = await query.CountAsync();
            magiaodiches = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            ViewBag.sotukhoa = totalItems;
            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(magiaodiches);
        }
        public async Task<IActionResult> XemMaGiaoDichCaNhan(int page = 1, int pageSize = 10)
        {

            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();
            ViewBag.tongsomagdcn = _context.Nghipheps
                .Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .Count();
            var applicationDbContext = _context.Magiaodiches.Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .Skip((page - 1) * pageSize)  // Bỏ qua các trang trước
                .Take(pageSize);
            var totalItems = await _context.Magiaodiches.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            return View(await applicationDbContext.ToListAsync());
        }
        public async Task<IActionResult> TimKiemMGDCaNhan(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();


            List<Magiaodich> magiaodiches;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties


            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Magiaodiches
                .Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .AsQueryable();

            ViewBag.tongsonp = _context.Magiaodiches
                .Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .Count();

            // Lọc theo từ khóa nếu có
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(p => p.MaGd.Contains(TuKhoa) || p.IdnhanVienNavigation.HoTen.Contains(TuKhoa));
                ViewBag.sotukhoa = await query.CountAsync();
            }


            // Tính tổng số bản ghi và phân trang
            totalItems = await query.CountAsync();
            magiaodiches = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            ViewBag.sotukhoa = totalItems;
            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(magiaodiches);
        }






































        // GET: Nguoidungs
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            var applicationDbContext = _context.Nguoidungs.Include(n => n.IdnhanVienNavigation).Include(n => n.IdquyenNavigation)
                .Skip((page - 1) * pageSize)  // Bỏ qua các trang trước
                .Take(pageSize);
            var totalItems = await _context.Nguoidungs.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            return View(await applicationDbContext.ToListAsync());
        }
        public async Task<IActionResult> TimKiemNguoiDung(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Nguoidung> nguoidungs;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Nguoidungs
                .Include(n => n.IdnhanVienNavigation)
                .Include(n => n.IdquyenNavigation)
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                // Lọc theo từ khóa
                query = query.Where(p => p.TenDn.Contains(TuKhoa) || p.IdnhanVienNavigation.HoTen.Contains(TuKhoa));
                totalItems = await query.CountAsync();
                nguoidungs = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }
            else
            {
                // Không lọc, lấy tất cả
                totalItems = await query.CountAsync();
                nguoidungs = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(nguoidungs);
        }
        public async Task<IActionResult> LocNDTheoQuyen(string trangThaiFilter = null, int page = 1, int pageSize = 10)
        {
            // Khởi tạo query cơ bản với Include
            var query = _context.Nguoidungs
                .Include(n => n.IdnhanVienNavigation)
                .Include(n => n.IdquyenNavigation)
                .AsQueryable();
            // Áp dụng điều kiện lọc nếu quyenFilter khác -1
            if (!string.IsNullOrEmpty(trangThaiFilter))
            {
                query = query.Where(n => n.IdquyenNavigation.Quyen1 == trangThaiFilter);
            }

            // Tính tổng số bản ghi sau khi lọc
            var totalItems = await query.CountAsync();
            ViewBag.quyenfilter = totalItems;

            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Áp dụng phân trang
            var nguoiDungs = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TrangThaiFilter = trangThaiFilter;

            // Gọi hàm GetData() (giả sử là để lấy dữ liệu bổ sung)
            GetData();

            return View(nguoiDungs);
        }
        // GET: Nguoidungs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nguoidung = await _context.Nguoidungs
                .Include(n => n.IdnhanVienNavigation)
                .Include(n => n.IdquyenNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nguoidung == null)
            {
                return NotFound();
            }

            GetData();
            return View(nguoidung);
        }

        // GET: Nguoidungs/Create
        public IActionResult Create()
        {
            ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen");
            ViewData["Idquyen"] = new SelectList(_context.Quyens, "Id", "Quyen1");

            GetData();
            return View();
        }

        // POST: Nguoidungs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string MatKhau, [Bind("Id,TenDn,MatKhau,NgayTao,Idquyen,IdnhanVien")] Nguoidung nguoidung)
        {
            //if (ModelState.IsValid)
            //{
            //    _context.Add(nguoidung);
            //    await _context.SaveChangesAsync();
            //    return RedirectToAction(nameof(Index));
            //}
            if (NguoidungExistsTenDN(nguoidung.TenDn))
            {
                TempData["ThemNDThatBai"] = "Tên đăng nhập đã tồn tại!";
                ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", nguoidung.IdnhanVien);
                ViewData["Idquyen"] = new SelectList(_context.Quyens, "Id", "Quyen1", nguoidung.Idquyen);
                GetData();
                return View(nguoidung);
            }
            if (NguoidungExistsNhanVien((int)nguoidung.IdnhanVien))
            {
                TempData["ThemNDThatBai"] = "Nhân viên đã có tài khoản!";
                ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", nguoidung.IdnhanVien);
                ViewData["Idquyen"] = new SelectList(_context.Quyens, "Id", "Quyen1", nguoidung.Idquyen);
                GetData();
                return View(nguoidung);
            }
            nguoidung.MatKhau = _passwordHasher.HashPassword(nguoidung, MatKhau);// mã hóa mk 
            _context.Add(nguoidung);
            await _context.SaveChangesAsync();
            TempData["ThemNDThanhCong"] = "Thêm người dùng thành công!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Nguoidungs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nguoidung = await _context.Nguoidungs.FindAsync(id);
            if (nguoidung == null)
            {
                return NotFound();
            }
            ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", nguoidung.IdnhanVien);
            ViewData["Idquyen"] = new SelectList(_context.Quyens, "Id", "Quyen1", nguoidung.Idquyen);
            GetData();
            return View(nguoidung);
        }

        // POST: Nguoidungs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string MatKhau, int id, [Bind("Id,TenDn,MatKhau,NgayTao,Idquyen,IdnhanVien")] Nguoidung nguoidung)
        {
            if (id != nguoidung.Id)
            {
                return NotFound();
            }

            if (NguoidungExistsTenDN(nguoidung.TenDn))
            {
                TempData["SuaNDThatBai"] = "Tên đăng nhập đã tồn tại!";
                ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", nguoidung.IdnhanVien);
                ViewData["Idquyen"] = new SelectList(_context.Quyens, "Id", "Quyen1", nguoidung.Idquyen);
                GetData();
                return View(nguoidung);
            }
            //if (ModelState.IsValid)
            //{
            try
            {
                nguoidung.MatKhau = _passwordHasher.HashPassword(nguoidung, MatKhau);// mã hóa mk 
                _context.Update(nguoidung);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NguoidungExists(nguoidung.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            TempData["SuaNguoiDung"] = "Cập nhật thông tin người dùng thành công!";
            return RedirectToAction(nameof(Index));
            //}
            ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", nguoidung.IdnhanVien);
            ViewData["Idquyen"] = new SelectList(_context.Quyens, "Id", "Quyen1", nguoidung.Idquyen);
            GetData();
            return View(nguoidung);
        }
        // GET: Nguoidungs/Edit/5
        public async Task<IActionResult> SuaTenDN(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Tìm người dùng
            var nguoidung = await _context.Nguoidungs
                .FirstOrDefaultAsync(m => m.Id == id);

            if (nguoidung == null)
            {
                return NotFound();
            }

            GetData();
            return View(nguoidung);
        }

        // POST: Nguoidungs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaTenDN(int? id, string tenDn)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Tìm người dùng
            var nguoidung = await _context.Nguoidungs
                .FirstOrDefaultAsync(m => m.Id == id);

            if (nguoidung == null)
            {
                return NotFound();
            }

            // Kiểm tra tên đăng nhập đã tồn tại
            if (_context.Nguoidungs.Any(e => e.TenDn == tenDn && e.Id != id))
            {
                TempData["SuaNDThatBai"] = "Tên đăng nhập đã tồn tại!";
                return RedirectToAction(nameof(SuaTenDN));
            }

            try
            {
                // Cập nhật tên đăng nhập
                nguoidung.TenDn = tenDn;
                _context.Update(nguoidung);
                await _context.SaveChangesAsync();

                TempData["SuaNguoiDung"] = "Cập nhật tên đăng nhập thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi cập nhật tên đăng nhập: " + ex.Message;
                return RedirectToAction(nameof(SuaTenDN));
            }
        }
        public async Task<IActionResult> CapLaiMatKhau(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Tìm người dùng
            var nguoidung = await _context.Nguoidungs
                .Include(h => h.IdnhanVienNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (nguoidung == null)
            {
                return NotFound();
            }

            nguoidung.MatKhau = "AQAAAAIAAYagAAAAEFpDgFmS1SU9UoRw0D4E6umLUoXEmqQdTXD9SW9YgTkIi/xMsAtcn/g/28gLSt8iSA==";
            try
            {
                _context.Update(nguoidung);
                await _context.SaveChangesAsync();

                TempData["CapLaiMatKhau"] = "Mật khẩu đã được cấp lại!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi cấp quyền: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));

        }
        public async Task<IActionResult> CapQuyenQuanLy(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Tìm người dùng
            var nguoidung = await _context.Nguoidungs
                .Include(h => h.IdnhanVienNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (nguoidung == null)
            {
                return NotFound();
            }

            // Kiểm tra xem quyền quản lý có tồn tại không
            var quyenQuanLy = await _context.Quyens
                .FirstOrDefaultAsync(q => q.Id == 1); // Giả sử 1 là Id của quyền quản lý

            if (quyenQuanLy == null)
            {
                TempData["Error"] = "Quyền quản lý không tồn tại trong hệ thống!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                nguoidung.Idquyen = 1;
                _context.Update(nguoidung);
                await _context.SaveChangesAsync();

                TempData["CapQuyen"] = "Quyền quản lý đã được cấp thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi cấp quyền: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> CapQuyenNhanVien(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Tìm người dùng
            var nguoidung = await _context.Nguoidungs
                .Include(h => h.IdnhanVienNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (nguoidung == null)
            {
                return NotFound();
            }

            // Kiểm tra xem quyền quản lý có tồn tại không
            var quyenQuanLy = await _context.Quyens
                .FirstOrDefaultAsync(q => q.Id == 2); // Giả sử 1 là Id của quyền quản lý

            if (quyenQuanLy == null)
            {
                TempData["Error"] = "Quyền nhân viên không tồn tại trong hệ thống!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                nguoidung.Idquyen = 2;
                _context.Update(nguoidung);
                await _context.SaveChangesAsync();

                TempData["CapQuyen"] = "Quyền nhân viên đã được cấp thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi cấp quyền: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> KhoaTaiKhoan(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Tìm người dùng
            var nguoidung = await _context.Nguoidungs
                .Include(h => h.IdnhanVienNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (nguoidung == null)
            {
                return NotFound();
            }

            // Kiểm tra xem quyền quản lý có tồn tại không
            var quyenQuanLy = await _context.Quyens
                .FirstOrDefaultAsync(q => q.Id == 3); // Giả sử 1 là Id của quyền quản lý

            if (quyenQuanLy == null)
            {
                TempData["Error"] = "Khóa tài khoản không tồn tại trong hệ thống!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                nguoidung.Idquyen = 3;
                _context.Update(nguoidung);
                await _context.SaveChangesAsync();

                TempData["CapQuyen"] = "Tài khoản đã được khóa!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi cấp quyền: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
        // GET: Nguoidungs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nguoidung = await _context.Nguoidungs
                .Include(n => n.IdnhanVienNavigation)
                .Include(n => n.IdquyenNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nguoidung == null)
            {
                return NotFound();
            }

            TempData["XoaNguoiDung"] = "Xóa người dùng thành công!";
            GetData();
            return View(nguoidung);
        }

        // POST: Nguoidungs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nguoidung = await _context.Nguoidungs.FindAsync(id);
            if (nguoidung != null)
            {
                _context.Nguoidungs.Remove(nguoidung);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NguoidungExists(int? id)
        {
            return _context.Nguoidungs.Any(e => e.Id == id);
        }

        private bool NguoidungExistsTenDN(string tendn)
        {
            return _context.Nguoidungs.Any(e => e.TenDn == tendn);
        }
        private bool NguoidungExistsNhanVien(int idnv)
        {
            return _context.Nguoidungs.Any(e => e.IdnhanVien == idnv);
        }


        public IActionResult Login()
        {
            GetData();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(string tendn, string matkhau)
        {
            var nd = await _context.Nguoidungs.FirstOrDefaultAsync(m => m.TenDn == tendn);
            if (nd != null && _passwordHasher.VerifyHashedPassword(nd, nd.MatKhau, matkhau) == PasswordVerificationResult.Success)
            {
                DateTime loginTime = DateTime.Now;
                HttpContext.Session.SetString("LoginTime", loginTime.ToString("dd/MM/yyyy HH:mm:ss")); // Lưu vào Session
                ViewBag.CurrentTime = HttpContext.Session.GetString("LoginTime");
                // Đăng nhập thành công, thực hiện các hành động cần thiết
                // Ví dụ: Ghi thông tin người dùng vào Session
                TempData["DangNhapThanhCong"] = "Đăng nhập thành công!";
                HttpContext.Session.SetString("nguoidung", nd.TenDn);
                return RedirectToAction(nameof(TongQuan));

            }
            else
            {
                TempData["DNNguoiDungTB"] = "Tên đăng nhập hoặc mật khẩu không chính xác!";
            }
            return RedirectToAction(nameof(Login));
        }

        public IActionResult Signout()
        {
            HttpContext.Session.SetString("nguoidung", "");
            return RedirectToAction("Login");
        }
        void GetData()
        {
            ViewBag.nhanviens = _context.Nhanviens.ToList();
            ViewBag.quoctichs = _context.Quoctiches.ToList();
            ViewBag.phongbans = _context.Phongbans.ToList();
            ViewBag.chucvus = _context.Chucvus.ToList();
            ViewBag.bangcaps = _context.Bangcaps.ToList();
            ViewBag.trangthais = _context.Trangthais.ToList();
            ViewBag.quyens = _context.Quyens.ToList();
            ViewBag.sonv = _context.Nhanviens.Count();
            ViewBag.sonhom = _context.Nhoms.Count();
            ViewBag.socongtac = _context.Congtacs.Count();
            ViewBag.sohdld = _context.Hopdonglaodongs.Count();
            ViewBag.soluong = _context.Luongs.Count();
            ViewBag.sond = _context.Nguoidungs.Count();

            ViewBag.NhanVienList = _context.Nhanviens
        .Select(nv => new { nv.Id, nv.HoTen })
        .ToList();
            ViewBag.NhomList = _context.Nhoms
                .Select(n => new { n.Id, n.MoTa })
                .ToList();

            if (HttpContext.Session.GetString("nguoidung") != "")
            {
                ViewBag.nguoidung = _context.Nguoidungs.FirstOrDefault(k => k.TenDn == HttpContext.Session.GetString("nguoidung"));
            }
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session

            ViewBag.tendn = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai)
                    .Select(n => n.TenDn)
                    .FirstOrDefault();
            if (ndhientai == "nldm")
            {
                ViewBag.nvhientai = null;


                ViewBag.trangthai = _context.Nguoidungs
                        .Where(n => n.TenDn == ndhientai)
                        .Select(n => n.IdnhanVienNavigation.IdtrangThaiNavigation.TrangThai1)
                        .FirstOrDefault();

                ViewBag.quyen = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.Idquyen)
                    .FirstOrDefault();

                ViewBag.hinhanh = _context.Nguoidungs
                        .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                        .Select(n => n.IdnhanVienNavigation.HinhAnh)
                        .FirstOrDefault();

                ViewBag.luongcoban = _context.Nguoidungs
                        .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                        .Select(n => n.IdnhanVienNavigation.LuongCoBan)
                        .FirstOrDefault();
            }
            else
            {
                var tennv = _context.Nguoidungs
                        .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                        .Select(n => n.IdnhanVienNavigation.HoTen)
                        .FirstOrDefault();
                ViewBag.tennguoidung = tennv;
                ViewBag.nvhientai = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai)
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();


                var idnv = _context.Nguoidungs
                        .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                        .Select(n => n.IdnhanVienNavigation.Id)
                        .FirstOrDefault();
                ViewBag.dangchoduyetcanhan = _context.Nghipheps
                    .Include(n => n.IdnhanVienNavigation)
                    .Where(n => n.IdnhanVienNavigation.Id == idnv)
                    .Where(n => n.TinhTrang == 1)
                    .Select(n => n.TinhTrang)
                    .Count();
                ViewBag.daduyetcanhan = _context.Nghipheps
                    .Include(n => n.IdnhanVienNavigation)
                    .Where(n => n.IdnhanVienNavigation.Id == idnv)
                    .Where(n => n.TinhTrang == 2)
                    .Select(n => n.TinhTrang)
                    .Count();
                ViewBag.khongduyetcanhan = _context.Nghipheps
                    .Include(n => n.IdnhanVienNavigation)
                    .Where(n => n.IdnhanVienNavigation.Id == idnv)
                    .Where(n => n.TinhTrang == 3)
                    .Select(n => n.TinhTrang)
                    .Count();

                ViewBag.soluongcanhan = _context.Luongs
                        .Where(n => n.IdnhanVienNavigation.Id == idnv)
                        .Count();
                ViewBag.trangthai = _context.Nguoidungs
                        .Where(n => n.TenDn == ndhientai)
                        .Select(n => n.IdnhanVienNavigation.IdtrangThaiNavigation.TrangThai1)
                        .FirstOrDefault();

                ViewBag.quyen = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.Idquyen)
                    .FirstOrDefault();

                ViewBag.hinhanh = _context.Nguoidungs
                        .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                        .Select(n => n.IdnhanVienNavigation.HinhAnh)
                        .FirstOrDefault();

                ViewBag.luongcoban = _context.Nguoidungs
                        .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                        .Select(n => n.IdnhanVienNavigation.LuongCoBan)
                        .FirstOrDefault();

            }



            ViewBag.tennhanviens = _context.Nhanviens // Thay NhanViens bằng bảng nhân viên của bạn
            .Select(e => new SelectListItem
            {
                Value = e.Id.ToString(),
                Text = e.HoTen // Thay TenNhanVien bằng trường tên thực tế
            }).ToList();

            ViewBag.trangthaict = _context.Congtacs
                    .Select(n => n.TrangThai)
                    .FirstOrDefault();

            ViewBag.dangcongtac = _context.Congtacs
                    .Where(n => n.TrangThai == 1)
                    .Count();

            ViewBag.daketthuc = _context.Congtacs
                    .Where(n => n.TrangThai == 0)
                    .Count();


            ViewBag.danghieuluc = _context.Hopdonglaodongs
                    .Where(n => n.TrangThai == 1)
                    .Count();

            ViewBag.sapdaohan = _context.Hopdonglaodongs
                    .Where(n => n.TrangThai == 2)
                    .Count();

            ViewBag.dahethan = _context.Hopdonglaodongs
                    .Where(n => n.TrangThai == 0)
                    .Count();





            ViewBag.dangchoduyet = _context.Nghipheps
                .Where(n => n.TinhTrang == 1)
                .Select(n => n.TinhTrang)
                .Count();
            ViewBag.daduyet = _context.Nghipheps
                .Where(n => n.TinhTrang == 2)
                .Select(n => n.TinhTrang)
                .Count();
            ViewBag.khongduyet = _context.Nghipheps
                .Where(n => n.TinhTrang == 3)
                .Select(n => n.TinhTrang)
                .Count();


            ViewBag.socongtacdhd = _context.Congtacs
                .Where(n => n.TrangThai == 1)
                .Count();
            ViewBag.socongtacdkt = _context.Congtacs
                .Where(n => n.TrangThai == 0)
                .Count();


            ViewBag.sopb = _context.Phongbans.Count();
            ViewBag.sott = _context.Trangthais.Count();
            ViewBag.sotg = _context.Tongiaos.Count();
            ViewBag.sotd = _context.Trinhdos.Count();
            ViewBag.soquyen = _context.Quyens.Count();
            ViewBag.soqt = _context.Quoctiches.Count();
            ViewBag.sopc = _context.Phucaps.Count();
            ViewBag.soktru = _context.Khoantrus.Count();
            ViewBag.sokthuong = _context.Khenthuongs.Count();
            ViewBag.sogt = _context.Gioitinhs.Count();
            ViewBag.sodt = _context.Dantocs.Count();
            ViewBag.socv = _context.Chucvus.Count();
            ViewBag.socm = _context.Chuyenmons.Count();
            ViewBag.sobc = _context.Bangcaps.Count();

            ViewBag.thuviec = _context.Nhanviens.Where(n => n.IdtrangThaiNavigation.TrangThai1 == "Thử việc").Count();
            ViewBag.danglamviec = _context.Nhanviens.Where(n => n.IdtrangThaiNavigation.TrangThai1 == "Đang làm việc").Count();
            ViewBag.tamnghi = _context.Nhanviens.Where(n => n.IdtrangThaiNavigation.TrangThai1 == "Tạm nghỉ").Count();
            ViewBag.nghiviec = _context.Nhanviens.Where(n => n.IdtrangThaiNavigation.TrangThai1 == "Nghỉ việc").Count();

            // Đếm số nhân viên theo từng phòng ban
            ViewBag.nvpkd = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Kinh doanh").Count();
            ViewBag.nvpmarketing = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Marketing").Count();
            ViewBag.nvpnansu = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Nhân sự").Count();
            ViewBag.nvpketoan = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Kế toán").Count();
            ViewBag.nvptaichinh = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Tài chính").Count();
            ViewBag.nvphanhchinh = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Hành chính").Count();
            ViewBag.nvpcntt = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Công nghệ thông tin").Count();
            ViewBag.nvpqlcl = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Quản lý chất lượng").Count();
            ViewBag.nvpsanxuat = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Sản xuất").Count();
            ViewBag.nvpncppt = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Nghiên cứu và Phát triển").Count();
            ViewBag.nvpdvkh = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Dịch vụ khách hàng").Count();
            ViewBag.nvpphaply = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Pháp lý").Count();
            ViewBag.nvpxaydung = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Xây dựng").Count();
            ViewBag.nvpmuasam = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Mua sắm").Count();
            ViewBag.nvpdaotao = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Đào tạo").Count();
            ViewBag.nvphtkt = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Hỗ trợ kỹ thuật").Count();
            ViewBag.nvptcsk = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Tổ chức sự kiện").Count();
            ViewBag.nvpdoingoai = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Đối ngoại").Count();
            ViewBag.nvpsangtao = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Sáng tạo").Count();
            ViewBag.nvpthietke = _context.Nhanviens.Where(n => n.IdphongBanNavigation.TenPb == "Phòng Thiết kế").Count();

            ViewBag.CurrentTime = HttpContext.Session.GetString("LoginTime");
        }








        public async Task<IActionResult> XemNV(int page = 1, int pageSize = 10)
        {
            var applicationDbContext = _context.Nhanviens.Include(n => n.IdbangCapNavigation).Include(n => n.IdchucVuNavigation).Include(n => n.IdchuyenMonNavigation).Include(n => n.IddanTocNavigation).Include(n => n.IdtrangThaiNavigation).Include(n => n.IdgioiTinhNavigation).Include(n => n.IdphongBanNavigation).Include(n => n.IdquocTichNavigation).Include(n => n.IdtonGiaoNavigation).Include(n => n.IdtrinhDoNavigation)
                .Skip((page - 1) * pageSize)  // Bỏ qua các trang trước
                .Take(pageSize);

            var totalItems = await _context.Nhanviens.CountAsync();

            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;

            GetData();
            return View(await applicationDbContext.ToListAsync());
        }
        public async Task<IActionResult> XemDanhSachNV(int page = 1, int pageSize = 10)
        {
            var applicationDbContext = _context.Nhanviens.Include(n => n.IdbangCapNavigation).Include(n => n.IdchucVuNavigation).Include(n => n.IdchuyenMonNavigation).Include(n => n.IddanTocNavigation).Include(n => n.IdtrangThaiNavigation).Include(n => n.IdgioiTinhNavigation).Include(n => n.IdphongBanNavigation).Include(n => n.IdquocTichNavigation).Include(n => n.IdtonGiaoNavigation).Include(n => n.IdtrinhDoNavigation)
                .Skip((page - 1) * pageSize)  // Bỏ qua các trang trước
                .Take(pageSize);

            var totalItems = await _context.Nhanviens.CountAsync();

            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;

            GetData();
            return View(await applicationDbContext.ToListAsync());
        }
        [HttpGet]
        public async Task<IActionResult> LocNhanVienView(string trangThaiFilter = null, string bangCapFilter = null, string chucVuFilter = null, string phongBanFilter = null, int page = 1, int pageSize = 10)
        {
            var query = _context.Nhanviens
                .Include(n => n.IdbangCapNavigation)
                .Include(n => n.IdchucVuNavigation)
                .Include(n => n.IdchuyenMonNavigation)
                .Include(n => n.IddanTocNavigation)
                .Include(n => n.IdtrangThaiNavigation)
                .Include(n => n.IdgioiTinhNavigation)
                .Include(n => n.IdphongBanNavigation)
                .Include(n => n.IdquocTichNavigation)
                .Include(n => n.IdtonGiaoNavigation)
                .Include(n => n.IdtrinhDoNavigation)
                .AsQueryable();

            // Áp dụng bộ lọc nếu có tham số từ query string
            if (!string.IsNullOrEmpty(trangThaiFilter))
            {
                query = query.Where(nv => nv.IdtrangThaiNavigation.TrangThai1 == trangThaiFilter);
            }
            if (!string.IsNullOrEmpty(bangCapFilter))
            {
                query = query.Where(nv => nv.IdbangCapNavigation.TenBc == bangCapFilter);
            }
            if (!string.IsNullOrEmpty(chucVuFilter))
            {
                query = query.Where(nv => nv.IdchucVuNavigation.TenCv == chucVuFilter);
            }
            if (!string.IsNullOrEmpty(phongBanFilter))
            {
                query = query.Where(nv => nv.IdphongBanNavigation.TenPb == phongBanFilter);
            }

            int totalItems = await query.CountAsync();
            ViewBag.quyenfilter = totalItems;
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var nhanVienList = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.TrangThaiFilter = trangThaiFilter;
            ViewBag.BangCapFilter = bangCapFilter;
            ViewBag.ChucVuFilter = chucVuFilter;
            ViewBag.PhongBanFilter = phongBanFilter;
            ViewBag.TotalItems = totalItems;

            // Truyền danh sách dữ liệu cho dropdown (nếu cần)
            ViewBag.TrangThais = await _context.Trangthais.ToListAsync();
            ViewBag.BangCaps = await _context.Bangcaps.ToListAsync();
            ViewBag.ChucVus = await _context.Chucvus.ToListAsync();
            ViewBag.PhongBans = await _context.Phongbans.ToListAsync();

            GetData();
            return View("LocNhanVienView", nhanVienList);
        }

        [HttpPost]
        public IActionResult LocNhanVien(string trangThaiFilter, string bangCapFilter, string chucVuFilter, string phongBanFilter, int page = 1, int pageSize = 10)
        {
            // Redirect sang action GET với các tham số lọc
            return RedirectToAction("LocNhanVienView", new { trangThaiFilter, bangCapFilter, chucVuFilter, phongBanFilter, page, pageSize });
        }
        public async Task<IActionResult> LocNVTheoTT(string trangThaiFilter, int page = 1, int pageSize = 10)
        {
            var applicationDbContext = _context.Nhanviens.Include(n => n.IdbangCapNavigation).Include(n => n.IdchucVuNavigation).Include(n => n.IdchuyenMonNavigation).Include(n => n.IddanTocNavigation).Include(n => n.IdtrangThaiNavigation).Include(n => n.IdgioiTinhNavigation).Include(n => n.IdphongBanNavigation).Include(n => n.IdquocTichNavigation).Include(n => n.IdtonGiaoNavigation).Include(n => n.IdtrinhDoNavigation)
                .Skip((page - 1) * pageSize)  // Bỏ qua các trang trước
                .Take(pageSize);
            if (!string.IsNullOrEmpty(trangThaiFilter))
            {
                applicationDbContext = _context.Nhanviens.Include(n => n.IdbangCapNavigation).Include(n => n.IdchucVuNavigation).Include(n => n.IdchuyenMonNavigation).Include(n => n.IddanTocNavigation).Include(n => n.IdtrangThaiNavigation).Include(n => n.IdgioiTinhNavigation).Include(n => n.IdphongBanNavigation).Include(n => n.IdquocTichNavigation).Include(n => n.IdtonGiaoNavigation).Include(n => n.IdtrinhDoNavigation)
                    .Where(nv => nv.IdtrangThaiNavigation.TrangThai1 == trangThaiFilter);
                ViewBag.quyenfilter = await applicationDbContext.CountAsync();
            }
            var totalItems = await _context.Nhanviens.CountAsync();

            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.TrangThaiFilter = trangThaiFilter;

            GetData();
            return View(await applicationDbContext.ToListAsync());
        }
        public async Task<IActionResult> LocNVTheoBC(string bangCapFilter, int page = 1, int pageSize = 10)
        {
            var applicationDbContext = _context.Nhanviens.Include(n => n.IdbangCapNavigation).Include(n => n.IdchucVuNavigation).Include(n => n.IdchuyenMonNavigation).Include(n => n.IddanTocNavigation).Include(n => n.IdtrangThaiNavigation).Include(n => n.IdgioiTinhNavigation).Include(n => n.IdphongBanNavigation).Include(n => n.IdquocTichNavigation).Include(n => n.IdtonGiaoNavigation).Include(n => n.IdtrinhDoNavigation)
                .Skip((page - 1) * pageSize)  // Bỏ qua các trang trước
                .Take(pageSize);
            if (!string.IsNullOrEmpty(bangCapFilter))
            {
                applicationDbContext = _context.Nhanviens.Include(n => n.IdbangCapNavigation).Include(n => n.IdchucVuNavigation).Include(n => n.IdchuyenMonNavigation).Include(n => n.IddanTocNavigation).Include(n => n.IdtrangThaiNavigation).Include(n => n.IdgioiTinhNavigation).Include(n => n.IdphongBanNavigation).Include(n => n.IdquocTichNavigation).Include(n => n.IdtonGiaoNavigation).Include(n => n.IdtrinhDoNavigation)
                    .Where(nv => nv.IdbangCapNavigation.TenBc == bangCapFilter);
                ViewBag.quyenfilter = await applicationDbContext.CountAsync();
            }
            var totalItems = await _context.Nhanviens.CountAsync();

            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.BangCapFilter = bangCapFilter;

            GetData();
            return View(await applicationDbContext.ToListAsync());
        }
        public async Task<IActionResult> LocNVTheoCV(string chucVuFilter, int page = 1, int pageSize = 10)
        {
            var applicationDbContext = _context.Nhanviens.Include(n => n.IdbangCapNavigation).Include(n => n.IdchucVuNavigation).Include(n => n.IdchuyenMonNavigation).Include(n => n.IddanTocNavigation).Include(n => n.IdtrangThaiNavigation).Include(n => n.IdgioiTinhNavigation).Include(n => n.IdphongBanNavigation).Include(n => n.IdquocTichNavigation).Include(n => n.IdtonGiaoNavigation).Include(n => n.IdtrinhDoNavigation)
                .Skip((page - 1) * pageSize)  // Bỏ qua các trang trước
                .Take(pageSize);
            if (!string.IsNullOrEmpty(chucVuFilter))
            {
                applicationDbContext = _context.Nhanviens.Include(n => n.IdbangCapNavigation).Include(n => n.IdchucVuNavigation).Include(n => n.IdchuyenMonNavigation).Include(n => n.IddanTocNavigation).Include(n => n.IdtrangThaiNavigation).Include(n => n.IdgioiTinhNavigation).Include(n => n.IdphongBanNavigation).Include(n => n.IdquocTichNavigation).Include(n => n.IdtonGiaoNavigation).Include(n => n.IdtrinhDoNavigation)
                    .Where(nv => nv.IdchucVuNavigation.TenCv == chucVuFilter);
                ViewBag.quyenfilter = await applicationDbContext.CountAsync();
            }
            var totalItems = await _context.Nhanviens.CountAsync();

            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.ChucVuFilter = chucVuFilter;

            GetData();
            return View(await applicationDbContext.ToListAsync());
        }
        public async Task<IActionResult> LocNVTheoPB(string phongBanFilter, int page = 1, int pageSize = 10)
        {
            var applicationDbContext = _context.Nhanviens.Include(n => n.IdbangCapNavigation).Include(n => n.IdchucVuNavigation).Include(n => n.IdchuyenMonNavigation).Include(n => n.IddanTocNavigation).Include(n => n.IdtrangThaiNavigation).Include(n => n.IdgioiTinhNavigation).Include(n => n.IdphongBanNavigation).Include(n => n.IdquocTichNavigation).Include(n => n.IdtonGiaoNavigation).Include(n => n.IdtrinhDoNavigation)
                .Skip((page - 1) * pageSize)  // Bỏ qua các trang trước
                .Take(pageSize);
            if (!string.IsNullOrEmpty(phongBanFilter))
            {
                applicationDbContext = _context.Nhanviens.Include(n => n.IdbangCapNavigation).Include(n => n.IdchucVuNavigation).Include(n => n.IdchuyenMonNavigation).Include(n => n.IddanTocNavigation).Include(n => n.IdtrangThaiNavigation).Include(n => n.IdgioiTinhNavigation).Include(n => n.IdphongBanNavigation).Include(n => n.IdquocTichNavigation).Include(n => n.IdtonGiaoNavigation).Include(n => n.IdtrinhDoNavigation)
                    .Where(nv => nv.IdphongBanNavigation.TenPb == phongBanFilter);
                ViewBag.quyenfilter = await applicationDbContext.CountAsync();
            }
            var totalItems = await _context.Nhanviens.CountAsync();

            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.PhongBanFilter = phongBanFilter;

            GetData();
            return View(await applicationDbContext.ToListAsync());
        }
        public async Task<IActionResult> TimKiemNhanVien(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Nhanvien> nhanviens;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để tải IdtrangThaiNavigation
            var query = _context.Nhanviens
                .Include(n => n.IdtrangThaiNavigation) // Tải dữ liệu trạng thái
                .AsQueryable();
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                // Lọc theo từ khóa
                query = query.Where(p => p.HoTen.Contains(TuKhoa) || p.MaNv.Contains(TuKhoa));
                totalItems = await query.CountAsync();
                nhanviens = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }
            else
            {
                // Không lọc, lấy tất cả
                totalItems = await query.CountAsync();
                nhanviens = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData(); // Giả sử hàm này không ghi đè nhanviens
            return View(nhanviens);

        }
        // GET: Nhanviens/Details/5
        public async Task<IActionResult> ChiTietNV(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhanvien = await _context.Nhanviens
                .Include(n => n.IdbangCapNavigation)
                .Include(n => n.IdchucVuNavigation)
                .Include(n => n.IdchuyenMonNavigation)
                .Include(n => n.IddanTocNavigation)
                .Include(n => n.IdtrangThaiNavigation)
                .Include(n => n.IdgioiTinhNavigation)
                .Include(n => n.IdphongBanNavigation)
                .Include(n => n.IdquocTichNavigation)
                .Include(n => n.IdtonGiaoNavigation)
                .Include(n => n.IdtrinhDoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nhanvien == null)
            {
                return NotFound();
            }

            GetData();
            return View(nhanvien);
        }
        //public IActionResult ThemNVBlockChain()
        //{
        //    ViewData["IdbangCap"] = new SelectList(_context.Bangcaps, "Id", "TenBc");
        //    ViewData["IdchucVu"] = new SelectList(_context.Chucvus, "Id", "TenCv");
        //    ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons, "Id", "TenCm");
        //    ViewData["IddanToc"] = new SelectList(_context.Dantocs, "Id", "TenDt");
        //    ViewData["IdtrangThai"] = new SelectList(_context.Trangthais, "Id", "TrangThai1");
        //    ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs, "Id", "GioiTinh1");
        //    ViewData["IdphongBan"] = new SelectList(_context.Phongbans, "Id", "TenPb");
        //    ViewData["IdquocTich"] = new SelectList(_context.Quoctiches, "Id", "TenQt");
        //    ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos, "Id", "TenTg");
        //    ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos, "Id", "TenTd");
        //    GetData();
        //    return View();
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> ThemNVBlockChain(IFormFile HinhAnh, [Bind("Id,MaNv,HoTen,NgaySinh,NoiSinh,DienThoaiNv,Email,NguyenQuan,HoKhau,ThuongTru,TamTru,Cccd,NgayCap,NoiCap,HinhAnh,LuongCoBan,IdtrangThai,IdgioiTinh,IdtrinhDo,IddanToc,IdphongBan,IdchucVu,IdbangCap,IdchuyenMon,IdquocTich,IdtonGiao")] Nhanvien nhanvien)
        //{
        //    var currentDate = DateOnly.FromDateTime(DateTime.Now);

        //    // Kiểm tra trùng lặp
        //    if (NhanvienExistsMaNV(nhanvien.MaNv))
        //    {
        //        TempData["ThemNVThatBai"] = "Mã nhân viên đã tồn tại!";
        //        return ViewWithData(nhanvien);
        //    }
        //    if (NhanvienExistsCCCD(nhanvien.Cccd))
        //    {
        //        TempData["ThemNVThatBai"] = "Căn cước công dân nhân viên đã tồn tại!";
        //        return ViewWithData(nhanvien);
        //    }

        //    // Kiểm tra độ tuổi
        //    int tuoi = TinhTuoi(nhanvien.NgaySinh, currentDate);
        //    if (tuoi < 15)
        //    {
        //        TempData["ThemNVThatBai"] = "Nhân viên phải từ 15 tuổi trở lên!";
        //        return ViewWithData(nhanvien);
        //    }
        //    if (nhanvien.NgaySinh.HasValue && nhanvien.NgaySinh.Value >= currentDate)
        //    {
        //        TempData["ThemNVThatBai"] = "Ngày sinh không hợp lệ!";
        //        return ViewWithData(nhanvien);
        //    }
        //    if (nhanvien.NgayCap > currentDate)
        //    {
        //        TempData["ThemNVThatBai"] = "Ngày cấp CCCD không hợp lệ!";
        //        return ViewWithData(nhanvien);
        //    }

        //    // Upload hình ảnh
        //    nhanvien.HinhAnh = Upload(HinhAnh);

        //    // Debug giá trị
        //    Console.WriteLine($"MaNv: '{nhanvien.MaNv}'");
        //    Console.WriteLine($"HoTen: '{nhanvien.HoTen}'");
        //    Console.WriteLine($"NgaySinh: '{(nhanvien.NgaySinh.HasValue ? nhanvien.NgaySinh.Value.ToDateTime(TimeOnly.MinValue).ToString("yyyy-MM-dd") : "null")}'");
        //    Console.WriteLine($"Cccd: '{nhanvien.Cccd}'");
        //    Console.WriteLine($"Email: '{nhanvien.Email}'");
        //    Console.WriteLine($"LuongCoBan: '{nhanvien.LuongCoBan}'");

        //    // Kết nối với Ethereum
        //    var account = new Account(_privateKey);
        //    var web3 = new Web3(account, _infuraUrl);
        //    var contract = web3.Eth.GetContract(_contractAbi, _contractAddress);

        //    // Gọi hàm addEmployee với try-catch
        //    try
        //    {
        //        var addEmployeeFunction = contract.GetFunction("addEmployee");
        //        var transactionHash = await addEmployeeFunction.SendTransactionAsync(
        //            account.Address,
        //            new AddEmployeeFunction
        //            {
        //                MaNv = nhanvien.MaNv ?? "",
        //                HoTen = nhanvien.HoTen ?? "",
        //                NgaySinh = nhanvien.NgaySinh.HasValue ? nhanvien.NgaySinh.Value.ToDateTime(TimeOnly.MinValue).ToString("yyyy-MM-dd") : "",
        //                Cccd = nhanvien.Cccd ?? "",
        //                Email = nhanvien.Email ?? "",
        //                LuongCoBan = nhanvien.LuongCoBan ?? 0
        //            }
        //        );

        //        // Lưu vào database
        //        _context.Add(nhanvien);
        //        await _context.SaveChangesAsync();

        //        TempData["ThemNV"] = "Thêm nhân viên thành công. Transaction Hash: " + transactionHash;
        //        return RedirectToAction(nameof(XemDanhSachNV));
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["ThemNVThatBai"] = $"Lỗi khi gửi giao dịch blockchain: {ex.Message}";
        //        return ViewWithData(nhanvien);
        //    }
        //}

        private IActionResult ViewWithData(Nhanvien nhanvien)
        {
            ViewData["IdbangCap"] = new SelectList(_context.Bangcaps, "Id", "TenBc", nhanvien.IdbangCap);
            ViewData["IdchucVu"] = new SelectList(_context.Chucvus, "Id", "TenCv", nhanvien.IdchucVu);
            ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons, "Id", "TenCm", nhanvien.IdchuyenMon);
            ViewData["IddanToc"] = new SelectList(_context.Dantocs, "Id", "TenDt", nhanvien.IddanToc);
            ViewData["IdtrangThai"] = new SelectList(_context.Trangthais, "Id", "TrangThai1", nhanvien.IdtrangThai);
            ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs, "Id", "GioiTinh1", nhanvien.IdgioiTinh);
            ViewData["IdphongBan"] = new SelectList(_context.Phongbans, "Id", "TenPb", nhanvien.IdphongBan);
            ViewData["IdquocTich"] = new SelectList(_context.Quoctiches, "Id", "TenQt", nhanvien.IdquocTich);
            ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos, "Id", "TenTg", nhanvien.IdtonGiao);
            ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos, "Id", "TenTd", nhanvien.IdtrinhDo);
            GetData();
            return View(nhanvien);
        }

        // GET: Nhanviens/Create
        public IActionResult ThemNV()
        {
            ViewData["IdbangCap"] = new SelectList(_context.Bangcaps, "Id", "TenBc");
            ViewData["IdchucVu"] = new SelectList(_context.Chucvus, "Id", "TenCv");
            ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons, "Id", "TenCm");
            ViewData["IddanToc"] = new SelectList(_context.Dantocs, "Id", "TenDt");
            ViewData["IdtrangThai"] = new SelectList(_context.Trangthais, "Id", "TrangThai1");
            ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs, "Id", "GioiTinh1");
            ViewData["IdphongBan"] = new SelectList(_context.Phongbans, "Id", "TenPb");
            ViewData["IdquocTich"] = new SelectList(_context.Quoctiches, "Id", "TenQt");
            ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos, "Id", "TenTg");
            ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos, "Id", "TenTd");
            GetData();
            return View();
        }

        // POST: Nhanviens/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemNV(IFormFile HinhAnh, [Bind("Id,MaNv,HoTen,NgaySinh,NoiSinh,DienThoaiNv,Email,NguyenQuan,HoKhau,ThuongTru,TamTru,Cccd,NgayCap,NoiCap,HinhAnh,LuongCoBan,IdtrangThai,IdgioiTinh,IdtrinhDo,IddanToc,IdphongBan,IdchucVu,IdbangCap,IdchuyenMon,IdquocTich,IdtonGiao")] Nhanvien nhanvien)
        {
            //if (ModelState.IsValid)
            //{
            //    _context.Add(nhanvien);
            //    await _context.SaveChangesAsync();
            //    return RedirectToAction(nameof(Index));
            //}

            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            if (NhanvienExistsMaNV(nhanvien.MaNv))
            {
                TempData["ThemNVThatBai"] = "Mã nhân viên đã tồn tại!";
                ViewData["IdbangCap"] = new SelectList(_context.Bangcaps, "Id", "TenBc", nhanvien.IdbangCap);
                ViewData["IdchucVu"] = new SelectList(_context.Chucvus, "Id", "TenCv", nhanvien.IdchucVu);
                ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons, "Id", "TenCm", nhanvien.IdchuyenMon);
                ViewData["IddanToc"] = new SelectList(_context.Dantocs, "Id", "TenDt", nhanvien.IddanToc);
                ViewData["IdtrangThai"] = new SelectList(_context.Trangthais, "Id", "TrangThai1", nhanvien.IdtrangThai);
                ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs, "Id", "GioiTinh1", nhanvien.IdgioiTinh);
                ViewData["IdphongBan"] = new SelectList(_context.Phongbans, "Id", "TenPb", nhanvien.IdphongBan);
                ViewData["IdquocTich"] = new SelectList(_context.Quoctiches, "Id", "TenQt", nhanvien.IdquocTich);
                ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos, "Id", "TenTg", nhanvien.IdtonGiao);
                ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos, "Id", "TenTd", nhanvien.IdtrinhDo);
                GetData();
                return View(nhanvien);
            }
            if (NhanvienExistsCCCD(nhanvien.Cccd))
            {
                TempData["ThemNVThatBai"] = "Căn cước công dân nhân viên đã tồn tại!";
                ViewData["IdbangCap"] = new SelectList(_context.Bangcaps, "Id", "TenBc", nhanvien.IdbangCap);
                ViewData["IdchucVu"] = new SelectList(_context.Chucvus, "Id", "TenCv", nhanvien.IdchucVu);
                ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons, "Id", "TenCm", nhanvien.IdchuyenMon);
                ViewData["IddanToc"] = new SelectList(_context.Dantocs, "Id", "TenDt", nhanvien.IddanToc);
                ViewData["IdtrangThai"] = new SelectList(_context.Trangthais, "Id", "TrangThai1", nhanvien.IdtrangThai);
                ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs, "Id", "GioiTinh1", nhanvien.IdgioiTinh);
                ViewData["IdphongBan"] = new SelectList(_context.Phongbans, "Id", "TenPb", nhanvien.IdphongBan);
                ViewData["IdquocTich"] = new SelectList(_context.Quoctiches, "Id", "TenQt", nhanvien.IdquocTich);
                ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos, "Id", "TenTg", nhanvien.IdtonGiao);
                ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos, "Id", "TenTd", nhanvien.IdtrinhDo);
                GetData();
                return View(nhanvien);
            }
            // Kiểm tra độ tuổi tối thiểu (15 tuổi) để ký hợp đồng lao động
            int tuoi = TinhTuoi(nhanvien.NgaySinh, currentDate);
            if (tuoi < 15)
            {
                TempData["ThemNVThatBai"] = "Nhân viên phải từ 15 tuổi trở lên!";
                ViewData["IdbangCap"] = new SelectList(_context.Bangcaps, "Id", "TenBc", nhanvien.IdbangCap);
                ViewData["IdchucVu"] = new SelectList(_context.Chucvus, "Id", "TenCv", nhanvien.IdchucVu);
                ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons, "Id", "TenCm", nhanvien.IdchuyenMon);
                ViewData["IddanToc"] = new SelectList(_context.Dantocs, "Id", "TenDt", nhanvien.IddanToc);
                ViewData["IdtrangThai"] = new SelectList(_context.Trangthais, "Id", "TrangThai1", nhanvien.IdtrangThai);
                ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs, "Id", "GioiTinh1", nhanvien.IdgioiTinh);
                ViewData["IdphongBan"] = new SelectList(_context.Phongbans, "Id", "TenPb", nhanvien.IdphongBan);
                ViewData["IdquocTich"] = new SelectList(_context.Quoctiches, "Id", "TenQt", nhanvien.IdquocTich);
                ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos, "Id", "TenTg", nhanvien.IdtonGiao);
                ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos, "Id", "TenTd", nhanvien.IdtrinhDo);
                GetData();
                return View(nhanvien);
            }
            if (nhanvien.NgaySinh >= currentDate)
            {
                TempData["ThemNVThatBai"] = "Ngày sinh không hợp lệ!";
                ViewData["IdbangCap"] = new SelectList(_context.Bangcaps, "Id", "TenBc", nhanvien.IdbangCap);
                ViewData["IdchucVu"] = new SelectList(_context.Chucvus, "Id", "TenCv", nhanvien.IdchucVu);
                ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons, "Id", "TenCm", nhanvien.IdchuyenMon);
                ViewData["IddanToc"] = new SelectList(_context.Dantocs, "Id", "TenDt", nhanvien.IddanToc);
                ViewData["IdtrangThai"] = new SelectList(_context.Trangthais, "Id", "TrangThai1", nhanvien.IdtrangThai);
                ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs, "Id", "GioiTinh1", nhanvien.IdgioiTinh);
                ViewData["IdphongBan"] = new SelectList(_context.Phongbans, "Id", "TenPb", nhanvien.IdphongBan);
                ViewData["IdquocTich"] = new SelectList(_context.Quoctiches, "Id", "TenQt", nhanvien.IdquocTich);
                ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos, "Id", "TenTg", nhanvien.IdtonGiao);
                ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos, "Id", "TenTd", nhanvien.IdtrinhDo);
                GetData();
                return View(nhanvien);
            }
            if (nhanvien.NgayCap > currentDate)
            {
                TempData["ThemNVThatBai"] = "Ngày cấp CCCD không hợp lệ!";
                ViewData["IdbangCap"] = new SelectList(_context.Bangcaps, "Id", "TenBc", nhanvien.IdbangCap);
                ViewData["IdchucVu"] = new SelectList(_context.Chucvus, "Id", "TenCv", nhanvien.IdchucVu);
                ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons, "Id", "TenCm", nhanvien.IdchuyenMon);
                ViewData["IddanToc"] = new SelectList(_context.Dantocs, "Id", "TenDt", nhanvien.IddanToc);
                ViewData["IdtrangThai"] = new SelectList(_context.Trangthais, "Id", "TrangThai1", nhanvien.IdtrangThai);
                ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs, "Id", "GioiTinh1", nhanvien.IdgioiTinh);
                ViewData["IdphongBan"] = new SelectList(_context.Phongbans, "Id", "TenPb", nhanvien.IdphongBan);
                ViewData["IdquocTich"] = new SelectList(_context.Quoctiches, "Id", "TenQt", nhanvien.IdquocTich);
                ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos, "Id", "TenTg", nhanvien.IdtonGiao);
                ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos, "Id", "TenTd", nhanvien.IdtrinhDo);
                GetData();
                return View(nhanvien);
            }

            nhanvien.HinhAnh = Upload(HinhAnh);
            _context.Add(nhanvien);
            await _context.SaveChangesAsync();
            TempData["ThemNV"] = "Thêm nhân viên thành công";
            return RedirectToAction(nameof(XemDanhSachNV));
        }
        // Hàm phụ để tính tuổi
        private int TinhTuoi(DateOnly? ngaySinh, DateOnly ngayHienTai)
        {
            int tuoi = ngayHienTai.Year - ngaySinh.Value.Year;
            if (ngayHienTai < ngaySinh.Value.AddYears(tuoi)) // Kiểm tra nếu chưa đến sinh nhật
                tuoi--;
            return tuoi;
        }
        // GET: Nhanviens/Edit/5
        public async Task<IActionResult> SuaNV(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhanvien = await _context.Nhanviens.FindAsync(id);
            if (nhanvien == null)
            {
                return NotFound();
            }

            ViewData["IdbangCap"] = new SelectList(_context.Bangcaps, "Id", "TenBc", nhanvien.IdbangCap);
            ViewData["IdchucVu"] = new SelectList(_context.Chucvus, "Id", "TenCv", nhanvien.IdchucVu);
            ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons, "Id", "TenCm", nhanvien.IdchuyenMon);
            ViewData["IddanToc"] = new SelectList(_context.Dantocs, "Id", "TenDt", nhanvien.IddanToc);
            ViewData["IdtrangThai"] = new SelectList(_context.Trangthais, "Id", "TrangThai1", nhanvien.IdtrangThai);
            ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs, "Id", "GioiTinh1", nhanvien.IdgioiTinh);
            ViewData["IdphongBan"] = new SelectList(_context.Phongbans, "Id", "TenPb", nhanvien.IdphongBan);
            ViewData["IdquocTich"] = new SelectList(_context.Quoctiches, "Id", "TenQt", nhanvien.IdquocTich);
            ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos, "Id", "TenTg", nhanvien.IdtonGiao);
            ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos, "Id", "TenTd", nhanvien.IdtrinhDo);
            GetData();
            return View(nhanvien);
        }

        // POST: Nhanviens/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaNV(IFormFile HinhAnh, int id, [Bind("Id,MaNv,HoTen,NgaySinh,NoiSinh,DienThoaiNv,Email,NguyenQuan,HoKhau,ThuongTru,TamTru,Cccd,NgayCap,NoiCap,HinhAnh,LuongCoBan,IdtrangThai,IdgioiTinh,IdtrinhDo,IddanToc,IdphongBan,IdchucVu,IdbangCap,IdchuyenMon,IdquocTich,IdtonGiao")] Nhanvien nhanvien)
        {
            if (id != nhanvien.Id)
            {
                return NotFound();
            }

            //if (ModelState.IsValid)
            //{
            try
            {
                // Tạo một tên file mới để tránh trùng lặp
                var fileName = Path.GetFileName(HinhAnh.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "anhthe", fileName);

                // Lưu tệp vào thư mục trên server
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await HinhAnh.CopyToAsync(stream);
                }

                // Cập nhật đường dẫn tệp vào đối tượng Mathang
                nhanvien.HinhAnh = $"\\{fileName}";
                _context.Update(nhanvien);
                await _context.SaveChangesAsync();
                TempData["SuaNV"] = "Sửa thông tin nhân viên thành công";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NhanvienExists(nhanvien.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
                //}
            }
            return RedirectToAction(nameof(XemDanhSachNV));
            ViewData["IdbangCap"] = new SelectList(_context.Bangcaps, "Id", "TenBc", nhanvien.IdbangCap);
            ViewData["IdchucVu"] = new SelectList(_context.Chucvus, "Id", "TenCv", nhanvien.IdchucVu);
            ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons, "Id", "TenCm", nhanvien.IdchuyenMon);
            ViewData["IddanToc"] = new SelectList(_context.Dantocs, "Id", "TenDt", nhanvien.IddanToc);
            ViewData["IdtrangThai"] = new SelectList(_context.Trangthais, "Id", "TrangThai1", nhanvien.IdtrangThai);
            ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs, "Id", "GioiTinh1", nhanvien.IdgioiTinh);
            ViewData["IdphongBan"] = new SelectList(_context.Phongbans, "Id", "TenPb", nhanvien.IdphongBan);
            ViewData["IdquocTich"] = new SelectList(_context.Quoctiches, "Id", "TenQt", nhanvien.IdquocTich);
            ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos, "Id", "TenTg", nhanvien.IdtonGiao);
            ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos, "Id", "TenTd", nhanvien.IdtrinhDo);
            GetData();
            return View(nhanvien);
        }

        // GET: Nhanviens/Delete/5
        public async Task<IActionResult> XoaNV(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhanvien = await _context.Nhanviens
                .Include(n => n.IdbangCapNavigation)
                .Include(n => n.IdchucVuNavigation)
                .Include(n => n.IdchuyenMonNavigation)
                .Include(n => n.IddanTocNavigation)
                .Include(n => n.IdtrangThaiNavigation)
                .Include(n => n.IdgioiTinhNavigation)
                .Include(n => n.IdphongBanNavigation)
                .Include(n => n.IdquocTichNavigation)
                .Include(n => n.IdtonGiaoNavigation)
                .Include(n => n.IdtrinhDoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nhanvien == null)
            {
                return NotFound();
            }

            GetData();
            return View(nhanvien);
        }

        // POST: Nhanviens/Delete/5
        [HttpPost, ActionName("XoaNV")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaNV(int id)
        {
            var nhanvien = await _context.Nhanviens.FindAsync(id);
            if (nhanvien != null)
            {
                _context.Nhanviens.Remove(nhanvien);
                TempData["XoaNV"] = "Xóa nhân viên thành công";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemDanhSachNV));
        }
        private bool NhanvienExists(int id)
        {
            return _context.Nhanviens.Any(e => e.Id == id);
        }

        private bool NhanvienExistsMaNV(string manv)
        {
            return _context.Nhanviens.Any(e => e.MaNv == manv);
        }
        private bool NhanvienExistsCCCD(string cccd)
        {
            return _context.Nhanviens.Any(e => e.Cccd == cccd);
        }
        // GET: Hiển thị form chấm công với lịch tháng
        //public IActionResult ChamCongNV(int? employeeId = null, string month = null)
        //{
        //    // Lấy employeeId từ tham số (nếu null thì mặc định 0)
        //    int selectedEmployeeId = employeeId ?? 0;

        //    // Xác định tháng: nếu không có thì dùng tháng hiện tại
        //    var currentMonth = string.IsNullOrEmpty(month)
        //        ? new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1)
        //        : DateOnly.Parse(month + "-01");

        //    // Khởi tạo model
        //    var model = new ChamCongViewModel
        //    {
        //        EmployeeId = selectedEmployeeId,
        //        Month = currentMonth,
        //        Dates = new List<DateOnly>()
        //    };

        //    // Khởi tạo danh sách nhân viên cho dropdown và đánh dấu Selected nếu khớp với selectedEmployeeId
        //    ViewBag.tennhanvienss = _context.Nhanviens.Select(nv => new SelectListItem
        //    {
        //        Value = nv.Id.ToString(),
        //        Text = nv.HoTen,
        //        Selected = nv.Id == selectedEmployeeId
        //    }).ToList();

        //    // Nếu đã chọn nhân viên, load dữ liệu chấm công và ngày nghỉ phép
        //    if (selectedEmployeeId > 0)
        //    {
        //        var existingAttendance = _context.Diemdanhs
        //            .Where(dd => dd.IdnhanVien == selectedEmployeeId &&
        //                         dd.TglamViec.Value.Month == currentMonth.Month &&
        //                         dd.TglamViec.Value.Year == currentMonth.Year)
        //            .Select(dd => dd.TglamViec.Value)
        //            .ToList();
        //        model.Dates = existingAttendance;

        //        var approvedLeaveDates = _context.Nghipheps
        //            .Where(np => np.IdnhanVien == selectedEmployeeId &&
        //                         np.TinhTrang == 2 &&
        //                         np.NgayNghi.Value.Month == currentMonth.Month &&
        //                         np.NgayNghi.Value.Year == currentMonth.Year)
        //            .Select(np => np.NgayNghi.Value)
        //            .ToList();
        //        ViewBag.ApprovedLeaveDates = approvedLeaveDates;
        //    }
        //    else
        //    {
        //        ViewBag.ApprovedLeaveDates = new List<DateOnly>();
        //    }

        //    GetData();
        //    return View(model);
        //}

        //// POST: Chấm công với các ngày được chọn
        //[HttpPost]
        //public async Task<IActionResult> ChamCongNV(ChamCongViewModel model, string month, string actionType = null)
        //{
        //    //int selectedEmployeeId = model.EmployeeId;

        //    //// Khởi tạo danh sách nhân viên cho dropdown
        //    //ViewBag.tennhanvienss = _context.Nhanviens.Select(nv => new SelectListItem
        //    //{
        //    //    Value = nv.Id.ToString(),
        //    //    Text = nv.HoTen,
        //    //    Selected = nv.Id == selectedEmployeeId
        //    //}).ToList();

        //    //// Khai báo existingAttendance ngoài khối try để sử dụng trong catch
        //    //List<DateOnly> existingAttendance = null;

        //    //try
        //    //{
        //    //    // Cập nhật Month từ input type="month" nếu có
        //    //    if (!string.IsNullOrEmpty(month))
        //    //    {
        //    //        model.Month = DateOnly.Parse(month + "-01");
        //    //    }

        //    //    if (model.Month == default)
        //    //    {
        //    //        ViewBag.ErrorMessage = "Vui lòng chọn tháng.";
        //    //        GetData();
        //    //        return View(model);
        //    //    }

        //    //    // Lấy danh sách ngày nghỉ phép được duyệt trong tháng cho nhân viên hiện tại
        //    //    var approvedLeaveDates = await _context.Nghipheps
        //    //        .Where(np => np.IdnhanVien == model.EmployeeId &&
        //    //                     np.TinhTrang == 2 &&
        //    //                     np.NgayNghi.Value.Month == model.Month.Month &&
        //    //                     np.NgayNghi.Value.Year == model.Month.Year)
        //    //        .Select(np => np.NgayNghi.Value)
        //    //        .ToListAsync();
        //    //    ViewBag.ApprovedLeaveDates = approvedLeaveDates;

        //    //    // Lấy danh sách chấm công hiện có của nhân viên hiện tại trong tháng được chọn
        //    //    existingAttendance = await _context.Diemdanhs
        //    //        .Where(dd => dd.IdnhanVien == model.EmployeeId &&
        //    //                     dd.TglamViec.Value.Month == model.Month.Month &&
        //    //                     dd.TglamViec.Value.Year == model.Month.Year)
        //    //        .Select(dd => dd.TglamViec.Value)
        //    //        .ToListAsync();

        //    //    // Debug: Kiểm tra dữ liệu gửi từ form và actionType
        //    //    Console.WriteLine($"model.Dates từ form trước khi xử lý: {string.Join(", ", model.Dates ?? new List<DateOnly>())}");
        //    //    Console.WriteLine($"actionType: {actionType}");

        //    //    // Lưu dữ liệu từ form trước khi reset
        //    //    var datesFromForm = model.Dates != null ? new List<DateOnly>(model.Dates) : new List<DateOnly>();

        //    //    // Reset Model.Dates về trạng thái chấm công thực tế của nhân viên hiện tại
        //    //    model.Dates = existingAttendance;

        //    //    // Nếu là hành động chuyển nhân viên hoặc tháng, chỉ làm mới giao diện
        //    //    if (actionType != "ChamCong")
        //    //    {
        //    //        GetData();
        //    //        return View(model);
        //    //    }

        //    //    // Xử lý chấm công khi nhấn nút "Chấm công"
        //    //    if (!datesFromForm.Any())
        //    //    {
        //    //        if (existingAttendance.Any())
        //    //        {
        //    //            ViewBag.Message = "Tháng này đã được chấm công.";
        //    //        }
        //    //        else
        //    //        {
        //    //            ViewBag.ErrorMessage = "Vui lòng chọn ít nhất một ngày để chấm công.";
        //    //        }
        //    //        GetData();
        //    //        return View(model);
        //    //    }

        //    //    // Kiểm tra các ngày từ form có thuộc tháng đã chọn không
        //    //    if (datesFromForm.Any(date => date.Month != model.Month.Month || date.Year != model.Month.Year))
        //    //    {
        //    //        ViewBag.ErrorMessage = "Các ngày được chọn không thuộc tháng đã chọn.";
        //    //        GetData();
        //    //        return View(model);
        //    //    }

        //    //    // Loại bỏ các ngày trùng với ngày nghỉ phép và ngày đã chấm công
        //    //    var validDates = datesFromForm.Except(approvedLeaveDates).ToList();
        //    //    var newDatesToAdd = validDates.Except(existingAttendance).Distinct().ToList();

        //    //    if (newDatesToAdd.Any())
        //    //    {
        //    //        var diemdanhList = newDatesToAdd.Select(date => new Diemdanh
        //    //        {
        //    //            IdnhanVien = model.EmployeeId,
        //    //            TglamViec = date,
        //    //            NgayTao = DateTime.Now
        //    //        }).ToList();

        //    //        await _context.Diemdanhs.AddRangeAsync(diemdanhList);
        //    //        await _context.SaveChangesAsync();
        //    //        ViewBag.SuccessMessage = "Chấm công thành công!";

        //    //        // Cập nhật lại Model.Dates sau khi lưu
        //    //        model.Dates = await _context.Diemdanhs
        //    //            .Where(dd => dd.IdnhanVien == model.EmployeeId &&
        //    //                         dd.TglamViec.Value.Month == model.Month.Month &&
        //    //                         dd.TglamViec.Value.Year == model.Month.Year)
        //    //            .Select(dd => dd.TglamViec.Value)
        //    //            .ToListAsync();
        //    //    }
        //    //    else
        //    //    {
        //    //        ViewBag.Message = "Không có ngày mới nào được chấm công. Các ngày đã chọn đều đã được chấm công hoặc là ngày nghỉ phép.";
        //    //    }

        //    //    GetData();
        //    //    return View(model);
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    ViewBag.ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
        //    //    model.Dates = existingAttendance ?? new List<DateOnly>();
        //    //    GetData();
        //    //    return View(model);
        //    //}


        //    int selectedEmployeeId = model.EmployeeId;

        //    // Khởi tạo danh sách nhân viên cho dropdown
        //    ViewBag.tennhanvienss = _context.Nhanviens.Select(nv => new SelectListItem
        //    {
        //        Value = nv.Id.ToString(),
        //        Text = nv.HoTen,
        //        Selected = nv.Id == selectedEmployeeId
        //    }).ToList();

        //    // Khai báo existingAttendance ngoài khối try để sử dụng trong catch
        //    List<DateOnly> existingAttendance = null;

        //    try
        //    {
        //        // Cập nhật Month từ input type="month" nếu có
        //        if (!string.IsNullOrEmpty(month))
        //        {
        //            model.Month = DateOnly.Parse(month + "-01");
        //        }

        //        if (model.Month == default)
        //        {
        //            ViewBag.ErrorMessage = "Vui lòng chọn tháng.";
        //            GetData();
        //            return View(model);
        //        }

        //        // Lấy danh sách ngày nghỉ phép được duyệt trong tháng cho nhân viên hiện tại
        //        var approvedLeaveDates = await _context.Nghipheps
        //            .Where(np => np.IdnhanVien == model.EmployeeId &&
        //                         np.TinhTrang == 2 &&
        //                         np.NgayNghi.Value.Month == model.Month.Month &&
        //                         np.NgayNghi.Value.Year == model.Month.Year)
        //            .Select(np => np.NgayNghi.Value)
        //            .ToListAsync();
        //        ViewBag.ApprovedLeaveDates = approvedLeaveDates;

        //        // Lấy danh sách chấm công hiện có của nhân viên hiện tại trong tháng được chọn
        //        existingAttendance = await _context.Diemdanhs
        //            .Where(dd => dd.IdnhanVien == model.EmployeeId &&
        //                         dd.TglamViec.Value.Month == model.Month.Month &&
        //                         dd.TglamViec.Value.Year == model.Month.Year)
        //            .Select(dd => dd.TglamViec.Value)
        //            .ToListAsync();

        //        // Debug: Kiểm tra dữ liệu gửi từ form và actionType
        //        Console.WriteLine($"model.Dates từ form trước khi xử lý: {string.Join(", ", model.Dates ?? new List<DateOnly>())}");
        //        Console.WriteLine($"existingAttendance trước khi xử lý: {string.Join(", ", existingAttendance)}");
        //        Console.WriteLine($"actionType: {actionType}");

        //        // Lưu dữ liệu từ form trước khi reset
        //        var datesFromForm = model.Dates != null ? new List<DateOnly>(model.Dates) : new List<DateOnly>();

        //        // Reset Model.Dates về trạng thái chấm công thực tế của nhân viên hiện tại
        //        model.Dates = existingAttendance;

        //        // Nếu là hành động chuyển nhân viên hoặc tháng, chỉ làm mới giao diện
        //        if (actionType != "ChamCong")
        //        {
        //            GetData();
        //            return View(model);
        //        }

        //        // Xử lý chấm công khi nhấn nút "Chấm công"
        //        // Các ngày cần thêm: có trong datesFromForm nhưng không có trong existingAttendance
        //        var datesToAdd = datesFromForm.Except(existingAttendance).Except(approvedLeaveDates).Distinct().ToList();

        //        // Các ngày cần xóa: có trong existingAttendance nhưng không có trong datesFromForm
        //        var datesToRemove = existingAttendance.Except(datesFromForm).ToList();

        //        // Thực hiện thêm và xóa trong cùng một transaction
        //        if (datesToAdd.Any() || datesToRemove.Any())
        //        {
        //            // Xóa các ngày không còn được check
        //            if (datesToRemove.Any())
        //            {
        //                var recordsToRemove = await _context.Diemdanhs
        //                    .Where(dd => dd.IdnhanVien == model.EmployeeId &&
        //                                 datesToRemove.Contains(dd.TglamViec.Value))
        //                    .ToListAsync();
        //                _context.Diemdanhs.RemoveRange(recordsToRemove);
        //            }

        //            // Thêm các ngày mới được check
        //            if (datesToAdd.Any())
        //            {
        //                var diemdanhList = datesToAdd.Select(date => new Diemdanh
        //                {
        //                    IdnhanVien = model.EmployeeId,
        //                    TglamViec = date,
        //                    NgayTao = DateTime.Now
        //                }).ToList();
        //                await _context.Diemdanhs.AddRangeAsync(diemdanhList);
        //            }

        //            await _context.SaveChangesAsync();

        //            // Cập nhật lại thông báo
        //            if (datesToAdd.Any() && datesToRemove.Any())
        //            {
        //                ViewBag.SuccessMessage = "Đã cập nhật chấm công: thêm và xóa ngày thành công!";
        //            }
        //            else if (datesToAdd.Any())
        //            {
        //                ViewBag.SuccessMessage = "Chấm công thành công!";
        //            }
        //            else if (datesToRemove.Any())
        //            {
        //                ViewBag.SuccessMessage = "Đã xóa ngày chấm công thành công!";
        //            }

        //            // Cập nhật lại Model.Dates sau khi lưu
        //            model.Dates = await _context.Diemdanhs
        //                .Where(dd => dd.IdnhanVien == model.EmployeeId &&
        //                             dd.TglamViec.Value.Month == model.Month.Month &&
        //                             dd.TglamViec.Value.Year == model.Month.Year)
        //                .Select(dd => dd.TglamViec.Value)
        //                .ToListAsync();
        //        }
        //        else
        //        {
        //            ViewBag.Message = "Không có thay đổi nào trong chấm công.";
        //        }

        //        GetData();
        //        return View(model);
        //    }
        //    catch (Exception ex)
        //    {
        //        ViewBag.ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
        //        model.Dates = existingAttendance ?? new List<DateOnly>();
        //        GetData();
        //        return View(model);
        //    }

        //}
        //[HttpPost]
        //public async Task<IActionResult> LuuChamCongDe(ChamCongViewModel model, string month)
        //{
        //    try
        //    {
        //        // Cập nhật Month từ input type="month"
        //        if (!string.IsNullOrEmpty(month))
        //        {
        //            model.Month = DateOnly.Parse(month + "-01");
        //        }

        //        // Kiểm tra hợp lệ: nhân viên, tháng, và danh sách ngày phải có dữ liệu
        //        if (model.EmployeeId <= 0)
        //        {
        //            ViewBag.ErrorMessage = "Vui lòng chọn nhân viên.";
        //            GetData();
        //            return View("ChamCongNV", model);
        //        }

        //        if (model.Month == default)
        //        {
        //            ViewBag.ErrorMessage = "Vui lòng chọn tháng.";
        //            GetData();
        //            return View("ChamCongNV", model);
        //        }

        //        if (model.Dates == null || !model.Dates.Any())
        //        {
        //            ViewBag.ErrorMessage = "Vui lòng chọn ít nhất một ngày chấm công.";
        //            GetData();
        //            return View("ChamCongNV", model);
        //        }

        //        // Xác nhận rằng các ngày được chọn đều thuộc tháng đã chọn
        //        if (model.Dates.Any(date => date.Month != model.Month.Month || date.Year != model.Month.Year))
        //        {
        //            ViewBag.ErrorMessage = "Các ngày được chọn không thuộc tháng đã chọn.";
        //            GetData();
        //            return View("ChamCongNV", model);
        //        }

        //        // --- Quy trình ghi đè chấm công ---
        //        // 1. Xoá tất cả các bản ghi chấm công cũ của nhân viên trong tháng đó
        //        var oldAttendances = _context.Diemdanhs
        //            .Where(dd => dd.IdnhanVien == model.EmployeeId &&
        //                         dd.TglamViec.Value.Month == model.Month.Month &&
        //                         dd.TglamViec.Value.Year == model.Month.Year);
        //        _context.Diemdanhs.RemoveRange(oldAttendances);

        //        // 2. Thêm mới các bản ghi chấm công từ danh sách ngày được chọn (loại bỏ trùng lặp)
        //        var newAttendances = model.Dates
        //            .Distinct()
        //            .Select(date => new Diemdanh
        //            {
        //                IdnhanVien = model.EmployeeId,
        //                TglamViec = date,
        //                NgayTao = DateTime.Now
        //            });

        //        await _context.Diemdanhs.AddRangeAsync(newAttendances);
        //        await _context.SaveChangesAsync();

        //        ViewBag.SuccessMessage = "Chấm công đã được ghi đè thành công!";

        //        // Load lại danh sách chấm công mới để hiển thị
        //        model.Dates = _context.Diemdanhs
        //            .Where(dd => dd.IdnhanVien == model.EmployeeId &&
        //                         dd.TglamViec.Value.Month == model.Month.Month &&
        //                         dd.TglamViec.Value.Year == model.Month.Year)
        //            .Select(dd => dd.TglamViec.Value)
        //            .ToList();

        //        // Load danh sách ngày nghỉ phép được duyệt trong tháng
        //        var approvedLeaveDates = await _context.Nghipheps
        //            .Where(np => np.IdnhanVien == model.EmployeeId &&
        //                         np.TinhTrang == 2 &&
        //                         np.NgayNghi.Value.Month == model.Month.Month &&
        //                         np.NgayNghi.Value.Year == model.Month.Year)
        //            .Select(np => np.NgayNghi.Value)
        //            .ToListAsync();
        //        ViewBag.ApprovedLeaveDates = approvedLeaveDates;

        //        GetData();
        //        return View("ChamCongNV", model);
        //    }
        //    catch (Exception ex)
        //    {
        //        ViewBag.ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
        //        GetData();
        //        return View("ChamCongNV", model);
        //    }
        //}



        // GET: Hiển thị form xem lại chấm công
        public IActionResult XemLaiChamCong(string month = null)
        {
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();
            // Xác định tháng: nếu không có thì dùng tháng hiện tại
            var currentMonths = string.IsNullOrEmpty(month)
                ? new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1)
                : DateOnly.Parse(month + "-01");
            ViewBag.songaynghiphep = _context.Nghipheps
                .Where(np => np.IdnhanVien == idnv &&
                             np.TinhTrang == 2 &&
                             np.NgayNghi.Value.Month == currentMonths.Month &&
                             np.NgayNghi.Value.Year == currentMonths.Year)
                .Select(np => np.NgayNghi.Value)
                .Count();
            GetData();
            var currentMonth = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1);
            return View(new ChamCongViewModel
            {
                Month = currentMonth,
                Dates = new List<DateOnly>()
            });
        }

        // POST: Xem lại chấm công
        [HttpPost]
        public async Task<IActionResult> XemLaiChamCong(ChamCongViewModel model, string month)
        {
            try
            {
                // Cập nhật Month từ input type="month"
                if (!string.IsNullOrEmpty(month))
                {
                    model.Month = DateOnly.Parse(month + "-01");
                }

                if (model.Month == default)
                {
                    ViewBag.ErrorMessage = "Vui lòng chọn tháng.";
                    GetData();
                    return View(model);
                }
                // Xác định tháng: nếu không có thì dùng tháng hiện tại
                var currentMonth = string.IsNullOrEmpty(month)
                    ? new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1)
                    : DateOnly.Parse(month + "-01");
                ViewBag.songaynghiphep = _context.Nghipheps
                    .Where(np => np.IdnhanVien == model.EmployeeId &&
                                 np.TinhTrang == 2 &&
                                 np.NgayNghi.Value.Month == currentMonth.Month &&
                                 np.NgayNghi.Value.Year == currentMonth.Year)
                    .Select(np => np.NgayNghi.Value)
                    .Count();

                var diemdanhList = await _context.Diemdanhs
                    .Where(dd => dd.IdnhanVien == model.EmployeeId &&
                                 dd.TglamViec.Value.Month == model.Month.Month &&
                                 dd.TglamViec.Value.Year == model.Month.Year)
                    .Include(dd => dd.IdnhanVienNavigation) // Giả sử có navigation property
                    .OrderBy(dd => dd.TglamViec)
                    .ToListAsync();


                var leaveDates = _context.Nghipheps
    .Where(np => np.IdnhanVien == model.EmployeeId &&
                 np.TinhTrang == 2 &&
                 np.NgayNghi.Value.Month == currentMonth.Month &&
                 np.NgayNghi.Value.Year == currentMonth.Year)
    .Select(np => np.NgayNghi.Value)
    .ToHashSet();

                ViewBag.leaveDates = leaveDates;


                // Tính số ngày chấm công
                int soNgayChamCong = diemdanhList.Count;
                ViewBag.songaychamcong = soNgayChamCong;

                // Tính số ngày làm việc trong tháng (không tính Chủ nhật)
                int soNgayLamViec = TinhSoNgayLamViecTrongThang(model.Month);
                ViewBag.songaylamviec = soNgayLamViec;
                // So sánh số ngày chấm công với số ngày phải làm việc
                ViewBag.trangThaiChamCong = soNgayChamCong >= soNgayLamViec
                    ? "Đã chấm công đủ ngày làm việc"
                    : $"Còn thiếu {soNgayLamViec - soNgayChamCong} ngày";


                if (!diemdanhList.Any())
                {
                    ViewBag.ErrorMessage = "Không tìm thấy dữ liệu chấm công cho tháng đã chọn.";
                }
                else
                {
                    ViewBag.DiemdanhList = diemdanhList;
                    //ViewBag.songaychamcong = diemdanhList.Count; // Ví dụ: số ngày chấm công = số bản ghi trong diemdanhList
                }

                GetData();
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
                GetData();
                return View(model);
            }
        }
        // GET: Hiển thị form xem chấm công toàn bộ nhân viên
        public IActionResult XemTatCaChamCongView(string month = null)
        {
            var currentMonth = string.IsNullOrEmpty(month)
                ? new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1)
                : DateOnly.Parse(month + "-01");

            ViewBag.Month = currentMonth;
            GetData();
            return View("XemTatCaChamCongView");
        }

        // POST: Xem và xuất chấm công toàn bộ nhân viên
        [HttpGet]
        public async Task<IActionResult> XemTatCaChamCong(string month, int page = 1, int pageSize = 10)
        {
            try
            {
                // Xác định tháng
                DateOnly selectedMonth;
                if (!string.IsNullOrEmpty(month) && DateOnly.TryParse(month + "-01", out var parsedMonth))
                {
                    selectedMonth = parsedMonth;
                }
                else
                {
                    selectedMonth = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1);
                }
                ViewBag.Month = selectedMonth;

                // Lấy danh sách tất cả nhân viên
                var danhSachNhanVien = await _context.Nguoidungs
                    .Include(n => n.IdnhanVienNavigation)
                    .Select(n => new { n.IdnhanVien, n.IdnhanVienNavigation.MaNv, n.IdnhanVienNavigation.HoTen })
                    .ToListAsync();

                // Lấy dữ liệu chấm công của tất cả nhân viên trong tháng đã chọn
                var diemdanhList = await _context.Diemdanhs
                    .Where(dd => dd.TglamViec.HasValue &&
                                 dd.TglamViec.Value.Month == selectedMonth.Month &&
                                 dd.TglamViec.Value.Year == selectedMonth.Year)
                    .Include(dd => dd.IdnhanVienNavigation)
                    .OrderBy(dd => dd.IdnhanVien)
                    .ThenBy(dd => dd.TglamViec)
                    .ToListAsync();

                // Lấy danh sách ngày nghỉ phép
                var leaveDates = await _context.Nghipheps
                    .Where(np => np.TinhTrang == 2 &&
                                 np.NgayNghi.HasValue &&
                                 np.NgayNghi.Value.Month == selectedMonth.Month &&
                                 np.NgayNghi.Value.Year == selectedMonth.Year)
                    .ToListAsync();

                // Tạo danh sách dữ liệu chấm công
                var chamCongDataFull = new List<object>();
                foreach (var nv in danhSachNhanVien)
                {
                    var soNgayChamCong = diemdanhList.Count(dd => dd.IdnhanVien == nv.IdnhanVien);
                    var soNgayNghiPhep = leaveDates.Count(np => np.IdnhanVien == nv.IdnhanVien);
                    var soNgayLamViec = TinhSoNgayLamViecTrongThang(selectedMonth);

                    chamCongDataFull.Add(new
                    {
                        IdNhanVien = nv.IdnhanVien,
                        MaNv = nv.MaNv,
                        HoTen = nv.HoTen,
                        SoNgayChamCong = soNgayChamCong,
                        SoNgayNghiPhep = soNgayNghiPhep,
                        SoNgayLamViec = soNgayLamViec,
                        TrangThai = soNgayChamCong >= soNgayLamViec ? "Đủ" : $"Thiếu {soNgayLamViec - soNgayChamCong}"
                    });
                }

                // Phân trang
                var totalItems = chamCongDataFull.Count;
                var totalPage = (int)Math.Ceiling((double)totalItems / pageSize);
                var chamCongDataPaged = chamCongDataFull
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Gán dữ liệu cho ViewBag
                ViewBag.ChamCongData = chamCongDataPaged;
                ViewBag.CurrentPage = page;
                ViewBag.TotalPage = totalPage;
                ViewBag.Month = selectedMonth;

                GetData();
                return View("XemTatCaChamCongView");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
                ViewBag.Month = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1);
                GetData();
                return View("XemTatCaChamCongView");
            }
        }
        // POST: Chỉ xử lý khi gửi form ban đầu
        [HttpPost]
        public async Task<IActionResult> XemTatCaChamCong(string month)
        {
            return await XemTatCaChamCong(month, 1, 10); // Chuyển hướng sang GET với trang 1
        }
        [HttpPost]
        public IActionResult ExportChamCongToExcel(string month)
        {
            try
            {
                // Xác định tháng
                DateOnly selectedMonth;
                if (!string.IsNullOrEmpty(month) && DateOnly.TryParse(month + "-01", out var parsedMonth))
                {
                    selectedMonth = parsedMonth;
                }
                else
                {
                    selectedMonth = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1);
                }

                // Lấy danh sách nhân viên
                var danhSachNhanVien = _context.Nguoidungs
                    .Include(n => n.IdnhanVienNavigation)
                    .Select(n => new { n.IdnhanVien, n.IdnhanVienNavigation.MaNv, n.IdnhanVienNavigation.HoTen })
                    .ToList();

                // Lấy dữ liệu chấm công
                var diemdanhList = _context.Diemdanhs
                    .Where(dd => dd.TglamViec.HasValue &&
                                 dd.TglamViec.Value.Month == selectedMonth.Month &&
                                 dd.TglamViec.Value.Year == selectedMonth.Year)
                    .Include(dd => dd.IdnhanVienNavigation)
                    .ToList();

                // Lấy danh sách ngày nghỉ phép
                var leaveDates = _context.Nghipheps
                    .Where(np => np.TinhTrang == 2 &&
                                 np.NgayNghi.HasValue &&
                                 np.NgayNghi.Value.Month == selectedMonth.Month &&
                                 np.NgayNghi.Value.Year == selectedMonth.Year)
                    .ToList();

                // Tạo file Excel bằng EPPlus
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("ChamCong");

                    // Tính số ngày trong tháng
                    int daysInMonth = DateTime.DaysInMonth(selectedMonth.Year, selectedMonth.Month);

                    // Tiêu đề cột
                    worksheet.Cells[1, 1].Value = "Mã nhân viên";
                    worksheet.Cells[1, 2].Value = "Họ Tên";
                    for (int day = 1; day <= daysInMonth; day++)
                    {
                        worksheet.Cells[1, day + 2].Value = day; // Ngày 1, 2, 3, ..., 31
                    }
                    worksheet.Cells[1, daysInMonth + 3].Value = "Tổng Ngày Chấm Công";
                    worksheet.Cells[1, daysInMonth + 4].Value = "Tổng Ngày Nghỉ Phép";
                    worksheet.Cells[1, daysInMonth + 5].Value = "Số Ngày Làm Việc";
                    worksheet.Cells[1, daysInMonth + 6].Value = "Trạng Thái";

                    // Đổ dữ liệu
                    int row = 2;
                    foreach (var nv in danhSachNhanVien)
                    {
                        worksheet.Cells[row, 1].Value = nv.MaNv;
                        worksheet.Cells[row, 2].Value = nv.HoTen;

                        var chamCongNhanVien = diemdanhList.Where(dd => dd.IdnhanVien == nv.IdnhanVien).ToList();
                        var nghiPhepNhanVien = leaveDates.Where(np => np.IdnhanVien == nv.IdnhanVien).ToList();
                        int soNgayChamCong = 0;

                        // Ghi trạng thái từng ngày
                        for (int day = 1; day <= daysInMonth; day++)
                        {
                            var currentDate = new DateOnly(selectedMonth.Year, selectedMonth.Month, day);
                            var isSunday = currentDate.DayOfWeek == DayOfWeek.Sunday;

                            if (chamCongNhanVien.Any(dd => dd.TglamViec.Value == currentDate))
                            {
                                worksheet.Cells[row, day + 2].Value = "X"; // Được chấm công
                                if (!isSunday) soNgayChamCong++;
                            }
                            else if (nghiPhepNhanVien.Any(np => np.NgayNghi.Value == currentDate))
                            {
                                worksheet.Cells[row, day + 2].Value = "P"; // Nghỉ phép
                            }
                            else if (isSunday)
                            {
                                worksheet.Cells[row, day + 2].Value = "CN"; // Chủ nhật
                            }
                            else
                            {
                                worksheet.Cells[row, day + 2].Value = "-"; // Không chấm công
                            }
                        }

                        // Tính tổng
                        var soNgayNghiPhep = nghiPhepNhanVien.Count;
                        var soNgayLamViec = TinhSoNgayLamViecTrongThang(selectedMonth);

                        worksheet.Cells[row, daysInMonth + 3].Value = soNgayChamCong;
                        worksheet.Cells[row, daysInMonth + 4].Value = soNgayNghiPhep;
                        worksheet.Cells[row, daysInMonth + 5].Value = soNgayLamViec;
                        worksheet.Cells[row, daysInMonth + 6].Value = soNgayChamCong >= soNgayLamViec ? "Đủ" : $"Thiếu {soNgayLamViec - soNgayChamCong}";

                        row++;
                    }

                    // Định dạng file
                    worksheet.Cells.AutoFitColumns();
                    worksheet.Cells[1, 1, 1, daysInMonth + 6].Style.Font.Bold = true; // In đậm tiêu đề
                    worksheet.Cells.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                    // Xuất file
                    var stream = new MemoryStream(package.GetAsByteArray());
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"ChamCong_{selectedMonth:yyyy-MM}.xlsx");
                }
            }
            catch (Exception ex)
            {
                // Trả về lỗi nếu có vấn đề
                return BadRequest($"Có lỗi xảy ra: {ex.Message}");
            }
        }
        // Hàm phụ để tính số ngày làm việc trong tháng (không tính Chủ nhật)
        private int TinhSoNgayLamViecTrongThang(DateOnly month)
        {
            // Lấy ngày đầu tiên và ngày cuối cùng của tháng
            var firstDay = month;
            var lastDay = month.AddMonths(1).AddDays(-1); // Ngày cuối tháng

            int soNgayLamViec = 0;
            var currentDay = firstDay;

            // Duyệt qua từng ngày trong tháng
            while (currentDay <= lastDay)
            {
                // Nếu không phải Chủ nhật (DayOfWeek.Sunday), tăng số ngày làm việc
                if (currentDay.ToDateTime(TimeOnly.MinValue).DayOfWeek != DayOfWeek.Sunday)
                {
                    soNgayLamViec++;
                }
                currentDay = currentDay.AddDays(1);
            }
            return soNgayLamViec;
        }
        // GET: Hiển thị form xem lại chấm công
        public IActionResult XemLaiChamCongCaNhan()
        {
            GetData();
            var currentMonth = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1);
            return View(new ChamCongViewModel
            {
                Month = currentMonth,
                Dates = new List<DateOnly>()
            });
        }

        // POST: Xem lại chấm công
        [HttpPost]
        public async Task<IActionResult> XemLaiChamCongCaNhan(ChamCongViewModel model, string month)
        {
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();
            try
            {
                // Cập nhật Month từ input type="month"
                if (!string.IsNullOrEmpty(month))
                {
                    model.Month = DateOnly.Parse(month + "-01");
                }

                if (model.Month == default)
                {
                    ViewBag.ErrorMessage = "Vui lòng chọn tháng.";
                    GetData();
                    return View(model);
                }

                // Xác định tháng: nếu không có thì dùng tháng hiện tại
                var currentMonth = string.IsNullOrEmpty(month)
                    ? new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1)
                    : DateOnly.Parse(month + "-01");
                ViewBag.songaynghiphep = _context.Nghipheps
                    .Where(np => np.IdnhanVien == model.EmployeeId &&
                                 np.TinhTrang == 2 &&
                                 np.NgayNghi.Value.Month == currentMonth.Month &&
                                 np.NgayNghi.Value.Year == currentMonth.Year)
                    .Select(np => np.NgayNghi.Value)
                    .Count();

                var leaveDates = _context.Nghipheps
    .Where(np => np.IdnhanVien == model.EmployeeId &&
                 np.TinhTrang == 2 &&
                 np.NgayNghi.Value.Month == currentMonth.Month &&
                 np.NgayNghi.Value.Year == currentMonth.Year)
    .Select(np => np.NgayNghi.Value)
    .ToHashSet();

                ViewBag.leaveDates = leaveDates;

                var diemdanhList = await _context.Diemdanhs
                    .Where(dd => dd.IdnhanVienNavigation.Id == idnv &&
                                 dd.TglamViec.Value.Month == model.Month.Month &&
                                 dd.TglamViec.Value.Year == model.Month.Year)
                    .Include(dd => dd.IdnhanVienNavigation) // Giả sử có navigation property
                    .OrderBy(dd => dd.TglamViec)
                    .ToListAsync();

                // Tính số ngày chấm công
                int soNgayChamCong = diemdanhList.Count;
                ViewBag.songaychamcong = soNgayChamCong;

                // Tính số ngày làm việc trong tháng (không tính Chủ nhật)
                int soNgayLamViec = TinhSoNgayLamViecTrongThang(model.Month);
                ViewBag.songaylamviec = soNgayLamViec;
                // So sánh số ngày chấm công với số ngày phải làm việc
                ViewBag.trangThaiChamCong = soNgayChamCong >= soNgayLamViec
                    ? "Đã chấm công đủ ngày làm việc"
                    : $"Còn thiếu {soNgayLamViec - soNgayChamCong} ngày";

                if (!diemdanhList.Any())
                {
                    ViewBag.ErrorMessage = "Không tìm thấy dữ liệu chấm công cho tháng đã chọn.";
                }
                else
                {
                    ViewBag.DiemdanhList = diemdanhList;
                    //ViewBag.songaychamcong = diemdanhList.Count; // Ví dụ: số ngày chấm công = số bản ghi trong diemdanhList
                }

                GetData();
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
                GetData();
                return View(model);
            }
        }










        public IActionResult TongQuan()
        {
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var quyen = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.Idquyen)
                    .FirstOrDefault();
            if (quyen == 3)
            {
                TempData["DNNguoiDungTB"] = "Tài khoản đã bị khóa!";
                HttpContext.Session.SetString("nguoidung", "");
                return RedirectToAction("Login");
            }
            else
            {
                GetData();
                return View();
            }
        }

        public async Task<IActionResult> ThongTinCaNhan(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhanvien = await _context.Nhanviens
                .Include(n => n.IdbangCapNavigation)
                .Include(n => n.IdchucVuNavigation)
                .Include(n => n.IdchuyenMonNavigation)
                .Include(n => n.IddanTocNavigation)
                .Include(n => n.IdtrangThaiNavigation)
                .Include(n => n.IdgioiTinhNavigation)
                .Include(n => n.IdphongBanNavigation)
                .Include(n => n.IdquocTichNavigation)
                .Include(n => n.IdtonGiaoNavigation)
                .Include(n => n.IdtrinhDoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nhanvien == null)
            {
                return NotFound();
            }
            GetData();
            return View(nhanvien);
        }

        public async Task<IActionResult> SuaThongTinCaNhan(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhanvien = await _context.Nhanviens.FindAsync(id);
            if (nhanvien == null)
            {
                return NotFound();
            }

            ViewData["IdbangCap"] = new SelectList(_context.Bangcaps, "Id", "TenBc", nhanvien.IdbangCap);
            ViewData["IdchucVu"] = new SelectList(_context.Chucvus, "Id", "TenCv", nhanvien.IdchucVu);
            ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons, "Id", "TenCm", nhanvien.IdchuyenMon);
            ViewData["IddanToc"] = new SelectList(_context.Dantocs, "Id", "TenDt", nhanvien.IddanToc);
            ViewData["IdtrangThai"] = new SelectList(_context.Trangthais, "Id", "TrangThai1", nhanvien.IdtrangThai);
            ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs, "Id", "GioiTinh1", nhanvien.IdgioiTinh);
            ViewData["IdphongBan"] = new SelectList(_context.Phongbans, "Id", "TenPb", nhanvien.IdphongBan);
            ViewData["IdquocTich"] = new SelectList(_context.Quoctiches, "Id", "TenQt", nhanvien.IdquocTich);
            ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos, "Id", "TenTg", nhanvien.IdtonGiao);
            ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos, "Id", "TenTd", nhanvien.IdtrinhDo);
            GetData();
            return View(nhanvien);
        }

        // POST: Nhanviens/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaThongTinCaNhan(IFormFile HinhAnh, int id, [Bind("Id,MaNv,HoTen,NgaySinh,NoiSinh,DienThoaiNv,Email,NguyenQuan,HoKhau,ThuongTru,TamTru,Cccd,NgayCap,NoiCap,HinhAnh,LuongCoBan,IdtrangThai,IdgioiTinh,IdtrinhDo,IddanToc,IdphongBan,IdchucVu,IdbangCap,IdchuyenMon,IdquocTich,IdtonGiao")] Nhanvien nhanvien)
        {
            if (id != nhanvien.Id)
            {
                return NotFound();
            }

            //if (ModelState.IsValid)
            //{
            try
            {
                // Tạo một tên file mới để tránh trùng lặp
                var fileName = Path.GetFileName(HinhAnh.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "anhthe", fileName);

                // Lưu tệp vào thư mục trên server
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await HinhAnh.CopyToAsync(stream);
                }

                // Cập nhật đường dẫn tệp vào đối tượng Mathang
                nhanvien.HinhAnh = $"\\{fileName}";
                _context.Update(nhanvien);
                await _context.SaveChangesAsync();
                TempData["SuaTTCaNhan"] = "Sửa thông tin cá nhân thành công!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NhanvienExists(nhanvien.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
                //}
            }
            return RedirectToAction(nameof(ThongTinCaNhan), new { id = nhanvien.Id });
            ViewData["IdbangCap"] = new SelectList(_context.Bangcaps, "Id", "TenBc", nhanvien.IdbangCap);
            ViewData["IdchucVu"] = new SelectList(_context.Chucvus, "Id", "TenCv", nhanvien.IdchucVu);
            ViewData["IdchuyenMon"] = new SelectList(_context.Chuyenmons, "Id", "TenCm", nhanvien.IdchuyenMon);
            ViewData["IddanToc"] = new SelectList(_context.Dantocs, "Id", "TenDt", nhanvien.IddanToc);
            ViewData["IdtrangThai"] = new SelectList(_context.Trangthais, "Id", "TrangThai1", nhanvien.IdtrangThai);
            ViewData["IdgioiTinh"] = new SelectList(_context.Gioitinhs, "Id", "GioiTinh1", nhanvien.IdgioiTinh);
            ViewData["IdphongBan"] = new SelectList(_context.Phongbans, "Id", "TenPb", nhanvien.IdphongBan);
            ViewData["IdquocTich"] = new SelectList(_context.Quoctiches, "Id", "TenQt", nhanvien.IdquocTich);
            ViewData["IdtonGiao"] = new SelectList(_context.Tongiaos, "Id", "TenTg", nhanvien.IdtonGiao);
            ViewData["IdtrinhDo"] = new SelectList(_context.Trinhdos, "Id", "TenTd", nhanvien.IdtrinhDo);
            GetData();
            return View(nhanvien);
        }

        public IActionResult DoiMatKhau()
        {
            GetData();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> DoiMatKhau(string tendn, string matkhaucu, string matkhaumoi)
        {
            var nd = await _context.Nguoidungs.FirstOrDefaultAsync(m => m.TenDn == tendn);
            var result = _passwordHasher.VerifyHashedPassword(nd, nd.MatKhau, matkhaucu);
            if (nd == null)
            {
                // Nếu không tìm thấy khách hàng, trả về lỗi hoặc redirect về trang thông báo lỗi
                TempData["SuccessMessage"] = "Không tìm thấy nhân viên!";
                GetData();
                return View(); // Trả lại form với thông báo lỗi
            }
            if (string.IsNullOrWhiteSpace(matkhaucu))
            {
                TempData["TrongMatKhauCu"] = "Mật khẩu cũ không được bỏ trống!";
                GetData();
                return View(); // Trả lại form nếu mật khẩu mới trống
            }
            if (result == PasswordVerificationResult.Failed)
            {
                TempData["SaiMatKhau"] = "Mật khẩu cũ không chính xác!";
                GetData();
                return View(); // Trả lại form nếu mật khẩu cũ không đúng
            }
            if (string.IsNullOrWhiteSpace(matkhaumoi))
            {
                TempData["TrongMatKhauMoi"] = "Mật khẩu mới không được bỏ trống!";
                GetData();
                return View(); // Trả lại form nếu mật khẩu mới trống
            }
            // Mã hóa mật khẩu mới
            var hashedPassword = _passwordHasher.HashPassword(nd, matkhaumoi);

            // Cập nhật mật khẩu
            nd.MatKhau = hashedPassword;

            // Kiểm tra tính hợp lệ của model trước khi lưu
            if (ModelState.IsValid)
            {
                TempData["DoiMatKhauThanhCong"] = "Đổi mật khẩu thành công!";
                _context.Update(nd);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(TongQuan));

        }

        public IActionResult QuanLyNoiDungKhac()
        {
            GetData();
            return View();
        }

        public IActionResult BieuDoNghiPhep(int? year = null, string viewType = "day")
        {
            var nghiPhepQuery = _context.Nghipheps
        .Where(n => n.TinhTrang == 2)
        .Include(n => n.IdnhanVienNavigation)
        .AsQueryable();

            // Lọc theo năm nếu có
            if (year.HasValue)
            {
                nghiPhepQuery = nghiPhepQuery.Where(n => n.NgayNghi.HasValue && n.NgayNghi.Value.Year == year.Value);
            }

            List<ChartData> chartData;

            if (string.Equals(viewType?.ToLower(), "year"))
            {
                // Đưa dữ liệu vào bộ nhớ trước khi sắp xếp
                var tempData = nghiPhepQuery
                    .GroupBy(n => n.NgayNghi.HasValue ? n.NgayNghi.Value.Year : 0)
                    .Select(g => new ChartData
                    {
                        Label = g.Key.ToString(),
                        Value = g.Count(),
                        NghiPhepDetails = g.Select(n => new NghiPhepDetail
                        {
                            NgayNghi = n.NgayNghi.HasValue ? n.NgayNghi.Value.ToString("dd/MM/yyyy") : "Không xác định",
                            NgayXinPhep = n.NgayXinPhep.HasValue ? n.NgayXinPhep.Value.ToString("dd/MM/yyyy HH:mm:ss") : "Không xác định",
                            LyDo = n.LyDo ?? "Không có lý do",
                            TenNhanVien = n.IdnhanVienNavigation != null ? n.IdnhanVienNavigation.HoTen : "Không xác định"
                        }).ToList()
                    })
                    .ToList(); // Chuyển sang client-side

                // Sắp xếp trên client-side
                chartData = tempData
                    .OrderBy(x =>
                    {
                        if (int.TryParse(x.Label, out int result))
                        {
                            return result;
                        }
                        return 0;
                    })
                    .ToList();
            }
            else if (string.Equals(viewType?.ToLower(), "month"))
            {
                // Nhóm theo tháng và năm
                var tempData = nghiPhepQuery.ToList(); // Chuyển sang client-side
                chartData = tempData
                    .GroupBy(n => n.NgayNghi.HasValue ? new { n.NgayNghi.Value.Month, n.NgayNghi.Value.Year } : new { Month = 0, Year = 0 })
                    .Select(g => new ChartData
                    {
                        Label = g.Key.Month != 0 ? $"{g.Key.Month:D2}/{g.Key.Year}" : "Không xác định",
                        Value = g.Count(),
                        NghiPhepDetails = g.Select(n => new NghiPhepDetail
                        {
                            NgayNghi = n.NgayNghi.HasValue ? n.NgayNghi.Value.ToString("dd/MM/yyyy") : "Không xác định",
                            NgayXinPhep = n.NgayXinPhep.HasValue ? n.NgayXinPhep.Value.ToString("dd/MM/yyyy HH:mm:ss") : "Không xác định",
                            LyDo = n.LyDo ?? "Không có lý do",
                            TenNhanVien = n.IdnhanVienNavigation != null ? n.IdnhanVienNavigation.HoTen : "Không xác định"
                        }).ToList()
                    })
                    .OrderBy(x =>
                    {
                        var parts = x.Label.Split('/');
                        if (parts.Length == 2 && int.TryParse(parts[1], out int yearResult))
                        {
                            return yearResult;
                        }
                        return 0;
                    })
                    .ThenBy(x =>
                    {
                        var parts = x.Label.Split('/');
                        if (parts.Length == 2 && int.TryParse(parts[0], out int monthResult))
                        {
                            return monthResult;
                        }
                        return 0;
                    })
                    .ToList();
            }
            else // Theo ngày (mặc định)
            {
                // Đưa dữ liệu vào bộ nhớ trước khi thực hiện các phép chiếu phức tạp
                var tempData = nghiPhepQuery.ToList(); // Chuyển sang client-side

                chartData = tempData
                    .GroupBy(n => n.NgayNghi)
                    .Select(g => new ChartData
                    {
                        Label = g.Key.HasValue ? g.Key.Value.ToString("yyyy-MM-dd") : "Không xác định",
                        Value = g.Count(),
                        NghiPhepDetails = g.Select(n => new NghiPhepDetail
                        {
                            NgayNghi = n.NgayNghi.HasValue ? n.NgayNghi.Value.ToString("dd/MM/yyyy") : "Không xác định",
                            NgayXinPhep = n.NgayXinPhep.HasValue ? n.NgayXinPhep.Value.ToString("dd/MM/yyyy HH:mm:ss") : "Không xác định",
                            LyDo = n.LyDo ?? "Không có lý do",
                            TenNhanVien = n.IdnhanVienNavigation != null ? n.IdnhanVienNavigation.HoTen : "Không xác định"
                        }).ToList()
                    })
                    .OrderBy(x => x.Label)
                    .ToList();
            }

            // Tổng số ngày nghỉ
            var tongSoNgayNghi = nghiPhepQuery.Count();
            // Tổng số ngày nghỉ trong khoảng thời gian được chọn
            int tongSoTrongKhoang;
            if (string.Equals(viewType?.ToLower(), "year") && year.HasValue)
            {
                tongSoTrongKhoang = nghiPhepQuery.Count(n => n.NgayNghi.HasValue && n.NgayNghi.Value.Year == year.Value);
            }
            else if (string.Equals(viewType?.ToLower(), "month") && year.HasValue)
            {
                tongSoTrongKhoang = nghiPhepQuery.Count(n => n.NgayNghi.HasValue && n.NgayNghi.Value.Year == year.Value);
            }
            else
            {
                tongSoTrongKhoang = tongSoNgayNghi; // Nếu không chọn năm hoặc viewType là "day", lấy tổng tất cả
            }
            // Truyền dữ liệu sang View
            ViewBag.Labels = System.Text.Json.JsonSerializer.Serialize(chartData.Select(x => x.Label));
            ViewBag.Values = System.Text.Json.JsonSerializer.Serialize(chartData.Select(x => x.Value));
            ViewBag.NghiPhepDetails = System.Text.Json.JsonSerializer.Serialize(chartData.Select(x => x.NghiPhepDetails));
            ViewBag.TongSoNgayNghi = tongSoNgayNghi;
            ViewBag.TongSoTrongKhoang = tongSoTrongKhoang;
            ViewBag.Years = _context.Nghipheps
                .Where(n => n.NgayNghi.HasValue)
                .Select(n => n.NgayNghi.Value.Year)
                .Distinct()
                .OrderBy(y => y)
                .ToList();
            ViewBag.SelectedYear = year;
            ViewBag.ViewType = viewType;

            GetData(); // Giữ nguyên nếu cần
            return View();
        }
        public IActionResult BieuDoLuong(string viewType = "month", int? year = null)
        {
            // Lấy dữ liệu từ bảng Luong với điều kiện
            var luongQuery = _context.Luongs
                .Where(l => l.TongThuNhap.HasValue && l.TrangThai == 2)
                .AsQueryable();
            // Lọc theo năm nếu có
            if (year.HasValue)
            {
                luongQuery = luongQuery.Where(l => l.Nam == year.Value);
            }
            List<ChartDataa> chartData;

            if (viewType.ToLower() == "year")
            {
                // Nhóm theo năm và giữ thông tin ngày chi
                chartData = luongQuery
                    .GroupBy(l => l.Nam)
                    .Select(g => new ChartDataa
                    {
                        Label = g.Key.ToString(), // Nhãn là năm
                        Value = (int)g.Sum(l => l.TongThuNhap.Value), // Tổng tiền lương
                        NgayChiDetails = g.Select(l => new NgayChiDetail
                        {
                            NgayChi = l.NgayChi.HasValue ? l.NgayChi.Value.ToString("dd/MM/yyyy HH:mm:ss") : "Không xác định",
                            TongThuNhap = l.TongThuNhap.Value
                        }).ToList() // Danh sách chi tiết ngày chi trong năm
                    })
                    .OrderBy(x => x.Label)
                    .ToList();
            }
            else // Theo tháng (mặc định)
            {
                chartData = luongQuery
                    .GroupBy(l => new { l.Thang, l.Nam })
                    .Select(g => new ChartDataa
                    {
                        Label = $"{g.Key.Thang:D2}/{g.Key.Nam}",
                        Value = (int)g.Sum(l => l.TongThuNhap.Value),
                        NgayChiDetails = g.Select(l => new NgayChiDetail
                        {
                            NgayChi = l.NgayChi.HasValue ? l.NgayChi.Value.ToString("dd/MM/yyyy HH:mm:ss") : "Không xác định",
                            TongThuNhap = l.TongThuNhap.Value
                        }).ToList()
                    })
                    .ToList(); // Chuyển sang client-side trước khi sắp xếp để debug

                // Kiểm tra Label
                foreach (var item in chartData)
                {
                    Console.WriteLine($"Label: {item.Label}");
                }

                chartData = chartData
                    .OrderBy(x =>
                    {
                        var parts = x.Label.Split('/');
                        return parts.Length == 2 && int.TryParse(parts[1], out int year) ? year : 0;
                    })
                    .ThenBy(x =>
                    {
                        var parts = x.Label.Split('/');
                        return parts.Length == 2 && int.TryParse(parts[0], out int month) ? month : 0;
                    })
                    .ToList();
            }

            // Tính tổng số lương chi tất cả
            var tongLuongChi = _context.Luongs
                .Where(l => l.TrangThai == 2) // Điều chỉnh TrangThai nếu cần
                .Sum(l => l.TongThuNhap ?? 0); // Xử lý null
            // Tổng số lương trong khoảng thời gian được chọn
            decimal tongLuongTrongKhoang;
            if (viewType.ToLower() == "year" && year.HasValue)
            {
                tongLuongTrongKhoang = (decimal)luongQuery.Sum(l => l.TongThuNhap.Value);
            }
            else if (viewType.ToLower() == "month" && year.HasValue)
            {
                tongLuongTrongKhoang = (decimal)luongQuery.Sum(l => l.TongThuNhap.Value);
            }
            else
            {
                tongLuongTrongKhoang = (decimal)tongLuongChi; // Nếu không chọn năm, lấy tổng tất cả
            }
            ViewBag.TongLuongChiTatCa = tongLuongChi.ToString("N0") + " VNĐ";
            ViewBag.TongLuongTrongKhoang = tongLuongTrongKhoang.ToString("N0") + " VNĐ";
            ViewBag.Labels = JsonConvert.SerializeObject(chartData.Select(x => x.Label));
            ViewBag.Values = JsonConvert.SerializeObject(chartData.Select(x => x.Value));
            ViewBag.NgayChiDetails = JsonConvert.SerializeObject(chartData.Select(x => x.NgayChiDetails));
            ViewBag.ViewType = viewType;
            ViewBag.Years = _context.Luongs
        .Where(l => l.Nam > 0)
        .Select((Luong l) => l.Nam)
        .Distinct()
        .OrderBy(y => y)
        .ToList();
            ViewBag.SelectedYear = year;

            GetData();
            return View();
        }
        // Định nghĩa class ChartData để tránh dùng dynamic
        private class ChartData
        {
            public string Label { get; set; }
            public int Value { get; set; }
            public List<NghiPhepDetail> NghiPhepDetails { get; set; }
        }
        // Class chi tiết nghỉ phép
        public class NghiPhepDetail
        {
            public string NgayNghi { get; set; }
            public string NgayXinPhep { get; set; }
            public string LyDo { get; set; }
            public string TenNhanVien { get; set; }
        }
        // Class hỗ trợ lưu dữ liệu biểu đồ
        public class ChartDataa
        {
            public string Label { get; set; }
            public int Value { get; set; }
            public List<NgayChiDetail> NgayChiDetails { get; set; }
        }

        // Class lưu thông tin chi tiết ngày chi
        public class NgayChiDetail
        {
            public string NgayChi { get; set; }
            public double TongThuNhap { get; set; }
        }
        public IActionResult BieuDo()
        {
            GetData();
            return View();
        }










        public async Task<IActionResult> XemPB(int page = 1, int pageSize = 10)
        {
            var totalItems = await _context.Phongbans.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            //return View(await applicationDbContext.ToListAsync());
            //return View(nhanhangs);
            return View(await _context.Phongbans.Skip((page - 1) * pageSize)
                                .Take(pageSize).ToListAsync());
        }

        public async Task<IActionResult> TimKiemPB(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Phongban> phongbans;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Kiểm tra pageSize hợp lệ
            if (pageSize <= 0) pageSize = 10; // Giá trị mặc định
            if (page < 1) page = 1; // Đảm bảo page không âm

            // Truy vấn cơ bản
            var query = _context.Phongbans.AsQueryable();

            // Lọc theo từ khóa nếu có
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(p => p.TenPb.Contains(TuKhoa));
                ViewBag.sotukhoa = await query.CountAsync();
            }

            // Tính tổng số bản ghi
            totalItems = await query.CountAsync();

            // Lấy dữ liệu phân trang
            phongbans = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;
            ViewBag.sotukhoa = totalItems;

            // Gọi GetData() nếu cần, đảm bảo xử lý lỗi
            try
            {
                GetData();
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                Console.WriteLine(ex.Message);
            }
            return View(phongbans);
        }
        public async Task<IActionResult> XoaPB(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phongban = await _context.Phongbans
                .FirstOrDefaultAsync(m => m.Id == id);
            if (phongban == null)
            {
                return NotFound();
            }

            GetData();
            return View(phongban);
        }

        // POST: Phongbans/Delete/5
        [HttpPost, ActionName("XoaPB")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaPB(int id)
        {
            var phongban = await _context.Phongbans.FindAsync(id);
            if (phongban != null)
            {
                _context.Phongbans.Remove(phongban);
            }

            TempData["XoaPBThanhCong"] = "Xóa thông tin phòng ban thành công!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> SuaPB(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phongban = await _context.Phongbans.FindAsync(id);
            if (phongban == null)
            {
                return NotFound();
            }
            GetData();
            return View(phongban);
        }

        // POST: Phongbans/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaPB(int id, [Bind("Id,TenPb,DienThoaiPb")] Phongban phongban)
        {
            if (id != phongban.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(phongban);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NguoidungExists(phongban.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuaPBThanhCong"] = "Sửa thông tin phòng ban thành công!";
                return RedirectToAction(nameof(XemPB));
            }
            GetData();
            return View(phongban);
        }
        public IActionResult ThemPB()
        {
            GetData();
            return View();
        }

        // POST: Phongbans/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemPB([Bind("Id,TenDn,DienThoaiPb")] Phongban phongban)
        {
            if (ModelState.IsValid)
            {
                TempData["ThemPBThanhCong"] = "Thêm thông tin phòng ban thành công!";
                _context.Add(phongban);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(XemPB));
            }

            GetData();
            return View(phongban);
        }
        // Hàm kiểm tra tồn tại (tương tự NguoidungExists)
        private bool PhongbanExists(int id)
        {
            return _context.Phongbans.Any(e => e.Id == id);
        }






        public async Task<IActionResult> XemDT(int page = 1, int pageSize = 10)
        {
            var totalItems = await _context.Dantocs.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            //return View(await applicationDbContext.ToListAsync());
            //return View(nhanhangs);
            return View(await _context.Dantocs.Skip((page - 1) * pageSize)
                                .Take(pageSize).ToListAsync());
        }
        public async Task<IActionResult> TimKiemDT(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Dantoc> dantocs;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Dantocs
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                // Lọc theo từ khóa
                query = query.Where(dt => dt.TenDt.Contains(TuKhoa));
                totalItems = await query.CountAsync();
                dantocs = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }
            else
            {
                // Không lọc, lấy tất cả
                totalItems = await query.CountAsync();
                dantocs = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(dantocs);
        }
        public async Task<IActionResult> XoaDT(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dantoc = await _context.Dantocs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (dantoc == null)
            {
                return NotFound();
            }

            GetData();
            return View(dantoc);
        }

        // POST: Phongbans/Delete/5
        [HttpPost, ActionName("XoaDT")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaDT(int id)
        {
            var dantoc = await _context.Dantocs.FindAsync(id);
            if (dantoc != null)
            {
                _context.Dantocs.Remove(dantoc);
            }

            TempData["XoaDTThanhCong"] = "Xóa dân tộc thành công!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemDT));
        }
        public async Task<IActionResult> SuaDT(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dantoc = await _context.Dantocs.FindAsync(id);
            if (dantoc == null)
            {
                return NotFound();
            }
            GetData();
            return View(dantoc);
        }

        // POST: Dantocs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaDT(int id, [Bind("Id,TenDt")] Dantoc dantoc)
        {
            if (id != dantoc.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(dantoc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NguoidungExists(dantoc.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuaDTThanhCong"] = "Sửa thông tin dân tộc thành công!";
                return RedirectToAction(nameof(XemDT));
            }
            GetData();
            return View(dantoc);
        }
        public IActionResult ThemDT()
        {
            GetData();
            return View();
        }

        // POST: Dantocs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemDT([Bind("Id,TenDt")] Dantoc dantoc)
        {
            if (ModelState.IsValid)
            {
                TempData["ThemDTThanhCong"] = "Thêm dân tộc thành công!";
                _context.Add(dantoc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(XemDT));
            }

            GetData();
            return View(dantoc);
        }
        // Hàm kiểm tra tồn tại (tương tự NguoidungExists)
        private bool DantocExists(int id)
        {
            return _context.Dantocs.Any(e => e.Id == id);
        }







        public async Task<IActionResult> XemTG(int page = 1, int pageSize = 10)
        {
            var totalItems = await _context.Tongiaos.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            //return View(await applicationDbContext.ToListAsync());
            //return View(nhanhangs);
            return View(await _context.Tongiaos.Skip((page - 1) * pageSize)
                                .Take(pageSize).ToListAsync());
        }
        public async Task<IActionResult> TimKiemTG(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Tongiao> tongiaos;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Tongiaos
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                // Lọc theo từ khóa
                query = query.Where(tg => tg.TenTg.Contains(TuKhoa));
                totalItems = await query.CountAsync();
                tongiaos = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }
            else
            {
                // Không lọc, lấy tất cả
                totalItems = await query.CountAsync();
                tongiaos = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(tongiaos);
        }
        // GET: Tongiaos/Delete/5
        public async Task<IActionResult> XoaTG(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tongiao = await _context.Tongiaos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tongiao == null)
            {
                return NotFound();
            }

            GetData();
            return View(tongiao);
        }

        // POST: Tongiaos/Delete/5
        [HttpPost, ActionName("XoaTG")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaTG(int id)
        {
            var tongiao = await _context.Tongiaos.FindAsync(id);
            if (tongiao != null)
            {
                _context.Tongiaos.Remove(tongiao);
            }

            TempData["XoaTGThanhCong"] = "Xóa tôn giáo thành công!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemTG));
        }

        // GET: Tongiaos/Edit/5
        public async Task<IActionResult> SuaTG(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tongiao = await _context.Tongiaos.FindAsync(id);
            if (tongiao == null)
            {
                return NotFound();
            }
            GetData();
            return View(tongiao);
        }

        // POST: Tongiaos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaTG(int id, [Bind("Id,TenTg")] Tongiao tongiao)
        {
            if (id != tongiao.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tongiao);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TongiaoExists(tongiao.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuaTGThanhCong"] = "Sửa thông tin tôn giáo thành công!";
                return RedirectToAction(nameof(XemTG));
            }
            GetData();
            return View(tongiao);
        }

        // GET: Tongiaos/Create
        public IActionResult ThemTG()
        {
            GetData();
            return View();
        }

        // POST: Tongiaos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemTG([Bind("Id,TenTg")] Tongiao tongiao)
        {
            if (ModelState.IsValid)
            {
                TempData["ThemTGThanhCong"] = "Thêm tôn giáo thành công!";
                _context.Add(tongiao);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(XemTG));
            }

            GetData();
            return View(tongiao);
        }

        // Hàm kiểm tra tồn tại (tương tự NguoidungExists)
        private bool TongiaoExists(int id)
        {
            return _context.Tongiaos.Any(e => e.Id == id);
        }





        public async Task<IActionResult> XemCV(int page = 1, int pageSize = 10)
        {
            var totalItems = await _context.Chucvus.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            //return View(await applicationDbContext.ToListAsync());
            //return View(nhanhangs);
            return View(await _context.Chucvus.Skip((page - 1) * pageSize)
                                .Take(pageSize).ToListAsync());
        }
        public async Task<IActionResult> TimKiemCV(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Chucvu> chucvus;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Chucvus
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                // Lọc theo từ khóa
                query = query.Where(cv => cv.TenCv.Contains(TuKhoa));
                totalItems = await query.CountAsync();
                chucvus = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }
            else
            {
                // Không lọc, lấy tất cả
                totalItems = await query.CountAsync();
                chucvus = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(chucvus);
        }
        // GET: Chucvus/Delete/5
        public async Task<IActionResult> XoaCV(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chucvu = await _context.Chucvus
                .FirstOrDefaultAsync(m => m.Id == id);
            if (chucvu == null)
            {
                return NotFound();
            }

            return View(chucvu);
        }

        // POST: Chucvus/Delete/5
        [HttpPost, ActionName("XoaCV")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaCV(int id)
        {
            var chucvu = await _context.Chucvus.FindAsync(id);
            if (chucvu != null)
            {
                _context.Chucvus.Remove(chucvu);
            }

            TempData["XoaCVThanhCong"] = "Xóa chức vụ thành công!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemCV));
        }

        // GET: Chucvus/Edit/5
        public async Task<IActionResult> SuaCV(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chucvu = await _context.Chucvus.FindAsync(id);
            if (chucvu == null)
            {
                return NotFound();
            }
            GetData();
            return View(chucvu);
        }

        // POST: Chucvus/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaCV(int id, [Bind("Id,TenCv")] Chucvu chucvu)
        {
            if (id != chucvu.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chucvu);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChucvuExists(chucvu.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuaCVThanhCong"] = "Sửa thông tin chức vụ thành công!";
                return RedirectToAction(nameof(XemCV));
            }
            GetData();
            return View(chucvu);
        }

        // GET: Chucvus/Create
        public IActionResult ThemCV()
        {
            GetData();
            return View();
        }

        // POST: Chucvus/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemCV([Bind("Id,TenCv")] Chucvu chucvu)
        {
            if (ModelState.IsValid)
            {
                TempData["ThemCVThanhCong"] = "Thêm chức vụ thành công!";
                _context.Add(chucvu);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(XemCV));
            }

            GetData();
            return View(chucvu);
        }

        // Hàm kiểm tra tồn tại
        private bool ChucvuExists(int id)
        {
            return _context.Chucvus.Any(e => e.Id == id);
        }







        public async Task<IActionResult> XemGT(int page = 1, int pageSize = 10)
        {
            var totalItems = await _context.Gioitinhs.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            //return View(await applicationDbContext.ToListAsync());
            //return View(nhanhangs);
            return View(await _context.Gioitinhs.Skip((page - 1) * pageSize)
                                .Take(pageSize).ToListAsync());
        }
        public async Task<IActionResult> TimKiemGT(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Gioitinh> gioitinhs;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Gioitinhs
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                // Lọc theo từ khóa
                query = query.Where(gt => gt.GioiTinh1.Contains(TuKhoa));
                totalItems = await query.CountAsync();
                gioitinhs = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }
            else
            {
                // Không lọc, lấy tất cả
                totalItems = await query.CountAsync();
                gioitinhs = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(gioitinhs);
        }
        // GET: Gioitinhs/Delete/5
        public async Task<IActionResult> XoaGT(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gioitinh = await _context.Gioitinhs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gioitinh == null)
            {
                return NotFound();
            }

            return View(gioitinh);
        }

        // POST: Gioitinhs/Delete/5
        [HttpPost, ActionName("XoaGT")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaGT(int id)
        {
            var gioitinh = await _context.Gioitinhs.FindAsync(id);
            if (gioitinh != null)
            {
                _context.Gioitinhs.Remove(gioitinh);
            }

            TempData["XoaGTThanhCong"] = "Xóa giới tính thành công!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemGT));
        }

        // GET: Gioitinhs/Edit/5
        public async Task<IActionResult> SuaGT(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gioitinh = await _context.Gioitinhs.FindAsync(id);
            if (gioitinh == null)
            {
                return NotFound();
            }
            GetData();
            return View(gioitinh);
        }

        // POST: Gioitinhs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaGT(int id, [Bind("Id,Gioitinh1")] Gioitinh gioitinh)
        {
            if (id != gioitinh.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gioitinh);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GioitinhExists(gioitinh.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuaGTThanhCong"] = "Sửa thông tin giới tính thành công!";
                return RedirectToAction(nameof(XemGT));
            }
            GetData();
            return View(gioitinh);
        }

        // GET: Gioitinhs/Create
        public IActionResult ThemGT()
        {
            GetData();
            return View();
        }

        // POST: Gioitinhs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemGT([Bind("Id,Gioitinh1")] Gioitinh gioitinh)
        {
            if (ModelState.IsValid)
            {
                TempData["ThemGTThanhCong"] = "Thêm giới tính thành công!";
                _context.Add(gioitinh);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(XemGT));
            }

            GetData();
            return View(gioitinh);
        }

        // Hàm kiểm tra tồn tại
        private bool GioitinhExists(int id)
        {
            return _context.Gioitinhs.Any(e => e.Id == id);
        }







        public async Task<IActionResult> XemKThuong(int page = 1, int pageSize = 10)
        {
            var query = _context.Khenthuongs;

            var totalItems = await query.CountAsync();
            var khenthuongs = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(k => new KhenThuongViewModel
                {
                    Id = k.Id,
                    LyDo = k.LyDo,
                    SoTienMacDinh = k.SoTienMacDinh,
                    NgayTao = (DateTime)k.NgayTao,
                    GhiChu = k.GhiChu
                })
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = (int)Math.Ceiling(totalItems / (double)pageSize);

            GetData();
            return View(khenthuongs);
        }
        public async Task<IActionResult> TimKiemKThuong(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            TuKhoa = TuKhoa?.Trim();
            var query = _context.Khenthuongs.AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(kt =>
                    kt.LyDo.Contains(TuKhoa) ||
                    (kt.SoTienMacDinh != null && kt.SoTienMacDinh.ToString().Contains(TuKhoa)) ||
                    (kt.GhiChu != null && kt.GhiChu.Contains(TuKhoa))
                );
            }

            var totalItems = await query.CountAsync();
            var khenthuongs = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(k => new KhenThuongViewModel
                {
                    Id = k.Id,
                    LyDo = k.LyDo,
                    SoTienMacDinh = k.SoTienMacDinh,
                    NgayTao = (DateTime)k.NgayTao,
                    GhiChu = k.GhiChu
                })
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = (int)Math.Ceiling(totalItems / (double)pageSize);
            ViewBag.tukhoa = TuKhoa;
            ViewBag.sotukhoa = totalItems;

            GetData();
            return View(khenthuongs);
        }
        // GET: Khenthuongs/Delete/5
        public async Task<IActionResult> XoaKThuong(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var khenthuong = await _context.Khenthuongs
                .Select(k => new KhenThuongViewModel
                {
                    Id = k.Id,
                    LyDo = k.LyDo,
                    SoTienMacDinh = k.SoTienMacDinh,
                    NgayTao = (DateTime)k.NgayTao,
                    GhiChu = k.GhiChu
                })
                .FirstOrDefaultAsync(k => k.Id == id);

            if (khenthuong == null)
            {
                return NotFound();
            }

            GetData();
            return View(khenthuong);
        }

        // POST: Khenthuongs/Delete/5
        [HttpPost, ActionName("XoaKThuong")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaKThuong(int id)
        {
            var khenthuong = await _context.Khenthuongs.FindAsync(id);
            if (khenthuong != null)
            {
                _context.Khenthuongs.Remove(khenthuong);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(XemKThuong));
        }

        // GET: Khenthuongs/Edit/5
        public async Task<IActionResult> SuaKThuong(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var khenthuong = await _context.Khenthuongs
                .Select(k => new KhenThuongViewModel
                {
                    Id = k.Id,
                    LyDo = k.LyDo,
                    SoTienMacDinh = k.SoTienMacDinh,
                    NgayTao = (DateTime)k.NgayTao,
                    GhiChu = k.GhiChu
                })
                .FirstOrDefaultAsync(k => k.Id == id);

            if (khenthuong == null)
            {
                return NotFound();
            }

            GetData();
            return View(khenthuong);
        }

        // POST: Khenthuongs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaKThuong(int id, KhenThuongViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var khenthuong = await _context.Khenthuongs.FindAsync(id);
                    if (khenthuong == null)
                    {
                        return NotFound();
                    }

                    // Cập nhật dữ liệu
                    khenthuong.LyDo = model.LyDo;
                    khenthuong.SoTienMacDinh = model.SoTienMacDinh;
                    khenthuong.NgayTao = model.NgayTao;
                    khenthuong.GhiChu = model.GhiChu;

                    _context.Update(khenthuong);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!KhenthuongExists(model.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                TempData["SuaKThuongThanhCong"] = "Sửa thông tin khen thưởng thành công!";
                return RedirectToAction(nameof(XemKThuong));
            }

            GetData();
            return View(model);
        }

        // GET: Khenthuongs/Create
        public IActionResult ThemKThuong()
        {
            GetData();
            return View(new KhenThuongViewModel());
        }

        // POST: Khenthuongs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemKThuong(KhenThuongViewModel model)
        {
            if (!ModelState.IsValid)
            {
                GetData();
                return View(model);
            }

            try
            {
                var khenThuong = new Khenthuong
                {
                    LyDo = model.LyDo,
                    SoTienMacDinh = model.SoTienMacDinh,
                    NgayTao = model.NgayTao,
                    GhiChu = model.GhiChu
                };

                _context.Khenthuongs.Add(khenThuong);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Thêm khen thưởng thành công!";
                return RedirectToAction("XemKThuong");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Lỗi khi thêm khen thưởng: {ex.Message}");
                GetData();
                return View(model);
            }
        }
        // GET: Khenthuongs/Details/5
        public async Task<IActionResult> ChiTietKThuong(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var khenthuong = await _context.Khenthuongs.Include(k => k.LuongKhenthuongs)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (khenthuong == null)
            {
                return NotFound();
            }

            GetData();
            return View(khenthuong);
        }
        // Hàm kiểm tra tồn tại
        private bool KhenthuongExists(int id)
        {
            return _context.Khenthuongs.Any(e => e.Id == id);
        }







        public async Task<IActionResult> XemKTru(int page = 1, int pageSize = 10)
        {
            var query = _context.Khoantrus;

            var totalItems = await query.CountAsync();
            var khoantrus = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(k => new KhoanTruViewModel
                {
                    Id = k.Id,
                    LyDo = k.LyDo,
                    SoTienMacDinh = k.SoTienMacDinh,
                    NgayTao = (DateTime)k.NgayTao,
                    GhiChu = k.GhiChu
                })
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = (int)Math.Ceiling(totalItems / (double)pageSize);

            GetData();
            return View(khoantrus);
        }

        public async Task<IActionResult> TimKiemKTru(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            TuKhoa = TuKhoa?.Trim();
            var query = _context.Khoantrus.AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(kt =>
                    kt.LyDo.Contains(TuKhoa) ||
                    (kt.SoTienMacDinh != null && kt.SoTienMacDinh.ToString().Contains(TuKhoa)) ||
                    (kt.GhiChu != null && kt.GhiChu.Contains(TuKhoa))
                );
            }

            var totalItems = await query.CountAsync();
            var khoantrus = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(k => new KhoanTruViewModel
                {
                    Id = k.Id,
                    LyDo = k.LyDo,
                    SoTienMacDinh = k.SoTienMacDinh,
                    NgayTao = (DateTime)k.NgayTao,
                    GhiChu = k.GhiChu
                })
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = (int)Math.Ceiling(totalItems / (double)pageSize);
            ViewBag.tukhoa = TuKhoa;
            ViewBag.sotukhoa = totalItems;

            GetData();
            return View(khoantrus);
        }
        // GET: KhoangTrus/Delete/5
        public async Task<IActionResult> XoaKTru(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var khoantru = await _context.Khoantrus
                .Select(k => new KhoanTruViewModel
                {
                    Id = k.Id,
                    LyDo = k.LyDo,
                    SoTienMacDinh = k.SoTienMacDinh,
                    NgayTao = (DateTime)k.NgayTao,
                    GhiChu = k.GhiChu
                })
                .FirstOrDefaultAsync(k => k.Id == id);

            if (khoantru == null)
            {
                return NotFound();
            }

            GetData();
            return View(khoantru);
        }

        // POST: KhoangTrus/Delete/5
        [HttpPost, ActionName("XoaKTru")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaKTru(int id)
        {
            var khoantru = await _context.Khoantrus.FindAsync(id);
            if (khoantru != null)
            {
                _context.Khoantrus.Remove(khoantru);
            }

            TempData["XoaKTruThanhCong"] = "Xóa khoản trừ thành công!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemKTru));
        }

        // GET: KhoangTrus/Edit/5
        public async Task<IActionResult> SuaKTru(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var khoantru = await _context.Khoantrus
                .Select(k => new KhoanTruViewModel
                {
                    Id = k.Id,
                    LyDo = k.LyDo,
                    SoTienMacDinh = k.SoTienMacDinh,
                    NgayTao = (DateTime)k.NgayTao,
                    GhiChu = k.GhiChu
                })
                .FirstOrDefaultAsync(k => k.Id == id);

            if (khoantru == null)
            {
                return NotFound();
            }

            GetData();
            return View(khoantru);
        }

        // POST: KhoangTrus/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaKTru(int id, KhoanTruViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var khoantru = await _context.Khoantrus.FindAsync(id);
                    if (khoantru == null)
                    {
                        return NotFound();
                    }

                    // Cập nhật dữ liệu
                    khoantru.LyDo = model.LyDo;
                    khoantru.SoTienMacDinh = model.SoTienMacDinh;
                    khoantru.NgayTao = model.NgayTao;
                    khoantru.GhiChu = model.GhiChu;

                    _context.Update(khoantru);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!KhoangTruExists(model.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                TempData["SuaKTruThanhCong"] = "Sửa thông tin khoản trừ thành công!";
                return RedirectToAction(nameof(XemKTru));
            }

            GetData();
            return View(model);
        }

        // GET: KhoangTrus/Create
        public IActionResult ThemKTru()
        {
            GetData();
            return View(new KhoanTruViewModel());
        }

        // POST: KhoangTrus/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemKTru(KhoanTruViewModel model)
        {
            if (!ModelState.IsValid)
            {
                GetData();
                return View(model);
            }

            try
            {
                var khoanTru = new Khoantru
                {
                    LyDo = model.LyDo,
                    SoTienMacDinh = model.SoTienMacDinh,
                    NgayTao = model.NgayTao,
                    GhiChu = model.GhiChu
                };

                _context.Khoantrus.Add(khoanTru);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Thêm khoản trừ thành công!";
                return RedirectToAction("XemKTru");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Lỗi khi thêm khoản trừ: {ex.Message}");
                GetData();
                return View(model);
            }
        }
        // GET: KhoangTrus/Details/5
        public async Task<IActionResult> ChiTietKTru(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var khoantru = await _context.Khoantrus
                .Include(k => k.LuongKhoantrus)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (khoantru == null)
            {
                return NotFound();
            }

            GetData();
            return View(khoantru);
        }
        // Hàm kiểm tra tồn tại
        private bool KhoangTruExists(int id)
        {
            return _context.Khoantrus.Any(e => e.Id == id);
        }









        public async Task<IActionResult> XemCM(int page = 1, int pageSize = 10)
        {
            var totalItems = await _context.Chuyenmons.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            //return View(await applicationDbContext.ToListAsync());
            //return View(nhanhangs);
            return View(await _context.Chuyenmons.Skip((page - 1) * pageSize)
                                .Take(pageSize).ToListAsync());
        }
        public async Task<IActionResult> TimKiemCM(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Chuyenmon> chuyenmons;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Chuyenmons
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                // Lọc theo từ khóa
                query = query.Where(gt => gt.TenCm.Contains(TuKhoa));
                totalItems = await query.CountAsync();
                chuyenmons = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }
            else
            {
                // Không lọc, lấy tất cả
                totalItems = await query.CountAsync();
                chuyenmons = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(chuyenmons);
        }
        // GET: Chuyenmons/Create
        public IActionResult ThemCM()
        {
            GetData();
            return View();
        }

        // POST: Chuyenmons/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemCM([Bind("Id,TenCm")] Chuyenmon chuyenmon)
        {
            if (ModelState.IsValid)
            {
                TempData["ThemCMThanhCong"] = "Thêm chuyên môn thành công!";
                _context.Add(chuyenmon);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(XemCM));
            }

            GetData();
            return View(chuyenmon);
        }

        // GET: Chuyenmons/Delete/5
        public async Task<IActionResult> XoaCM(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chuyenmon = await _context.Chuyenmons
                .FirstOrDefaultAsync(m => m.Id == id);
            if (chuyenmon == null)
            {
                return NotFound();
            }

            GetData();
            return View(chuyenmon);
        }

        // POST: Chuyenmons/Delete/5
        [HttpPost, ActionName("XoaCM")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaCM(int id)
        {
            var chuyenmon = await _context.Chuyenmons.FindAsync(id);
            if (chuyenmon != null)
            {
                _context.Chuyenmons.Remove(chuyenmon);
            }

            TempData["XoaCMThanhCong"] = "Xóa chuyên môn thành công!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemCM));
        }

        // GET: Chuyenmons/Edit/5
        public async Task<IActionResult> SuaCM(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chuyenmon = await _context.Chuyenmons.FindAsync(id);
            if (chuyenmon == null)
            {
                return NotFound();
            }
            GetData();
            return View(chuyenmon);
        }

        // POST: Chuyenmons/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaCM(int id, [Bind("Id,TenCm")] Chuyenmon chuyenmon)
        {
            if (id != chuyenmon.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chuyenmon);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChuyenmonExists(chuyenmon.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuaCMThanhCong"] = "Sửa thông tin chuyên môn thành công!";
                return RedirectToAction(nameof(XemCM));
            }
            GetData();
            return View(chuyenmon);
        }

        // Hàm kiểm tra tồn tại
        private bool ChuyenmonExists(int id)
        {
            return _context.Chuyenmons.Any(e => e.Id == id);
        }







        public async Task<IActionResult> XemPC(int page = 1, int pageSize = 10)
        {
            var query = _context.Phucaps;

            var totalItems = await query.CountAsync();
            var phuCaps = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PhuCapViewModel
                {
                    Id = p.Id,
                    LyDo = p.LyDo,
                    SoTienMacDinh = p.SoTienMacDinh,
                    NgayTao = (DateTime)p.NgayTao,
                    GhiChu = p.GhiChu
                })
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = (int)Math.Ceiling(totalItems / (double)pageSize);

            GetData();
            return View(phuCaps);
        }

        public async Task<IActionResult> TimKiemPC(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            TuKhoa = TuKhoa?.Trim();
            var query = _context.Phucaps.AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(pc =>
                    pc.LyDo.Contains(TuKhoa) ||
                    (pc.SoTienMacDinh != null && pc.SoTienMacDinh.ToString().Contains(TuKhoa)) ||
                    (pc.GhiChu != null && pc.GhiChu.Contains(TuKhoa))
                );
            }

            var totalItems = await query.CountAsync();
            var phuCaps = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PhuCapViewModel
                {
                    Id = p.Id,
                    LyDo = p.LyDo,
                    SoTienMacDinh = p.SoTienMacDinh,
                    NgayTao = (DateTime)p.NgayTao,
                    GhiChu = p.GhiChu
                })
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = (int)Math.Ceiling(totalItems / (double)pageSize);
            ViewBag.tukhoa = TuKhoa;
            ViewBag.sotukhoa = totalItems;

            GetData();
            return View(phuCaps);
        }
        // GET: Phucaps/Delete/5
        public async Task<IActionResult> XoaPC(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phuCap = await _context.Phucaps
                .Select(p => new PhuCapViewModel
                {
                    Id = p.Id,
                    LyDo = p.LyDo,
                    SoTienMacDinh = p.SoTienMacDinh,
                    NgayTao = (DateTime)p.NgayTao,
                    GhiChu = p.GhiChu
                })
                .FirstOrDefaultAsync(p => p.Id == id);

            if (phuCap == null)
            {
                return NotFound();
            }

            GetData();
            return View(phuCap);
        }

        // POST: Phucaps/Delete/5
        [HttpPost, ActionName("XoaPC")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaPC(int id)
        {
            var phucap = await _context.Phucaps.FindAsync(id);
            if (phucap != null)
            {
                _context.Phucaps.Remove(phucap);
            }

            TempData["XoaPCThanhCong"] = "Xóa phụ cấp thành công!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemPC));
        }

        // GET: Phucaps/Edit/5
        public async Task<IActionResult> SuaPC(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phuCap = await _context.Phucaps
                .Select(p => new PhuCapViewModel
                {
                    Id = p.Id,
                    LyDo = p.LyDo,
                    SoTienMacDinh = p.SoTienMacDinh,
                    NgayTao = (DateTime)p.NgayTao,
                    GhiChu = p.GhiChu
                })
                .FirstOrDefaultAsync(p => p.Id == id);

            if (phuCap == null)
            {
                return NotFound();
            }

            GetData();
            return View(phuCap);
        }

        // POST: Phucaps/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaPC(int id, PhuCapViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var phuCap = await _context.Phucaps.FindAsync(id);
                    if (phuCap == null)
                    {
                        return NotFound();
                    }

                    phuCap.LyDo = model.LyDo;
                    phuCap.SoTienMacDinh = model.SoTienMacDinh;
                    phuCap.NgayTao = model.NgayTao;
                    phuCap.GhiChu = model.GhiChu;

                    _context.Update(phuCap);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PhucapExists(model.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuaPCThanhCong"] = "Sửa thông tin phụ cấp thành công!";
                return RedirectToAction(nameof(XemPC));
            }
            GetData();
            return View(model);
        }

        // GET: Phucaps/Create
        public IActionResult ThemPC()
        {
            GetData();
            return View(new PhuCapViewModel());
        }

        // POST: Phucaps/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemPC(PhuCapViewModel model)
        {
            if (!ModelState.IsValid)
            {
                GetData();
                return View(model);
            }

            try
            {
                var phuCap = new Phucap
                {
                    LyDo = model.LyDo,
                    SoTienMacDinh = model.SoTienMacDinh,
                    NgayTao = model.NgayTao,
                    GhiChu = model.GhiChu
                };

                _context.Phucaps.Add(phuCap);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Thêm phụ cấp thành công!";
                return RedirectToAction("XemPC");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Lỗi khi thêm phụ cấp: {ex.Message}");
                GetData();
                return View(model);
            }
        }
        // GET: Phucaps/Details/5
        public async Task<IActionResult> ChiTietPC(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phucap = await _context.Phucaps.Include(k => k.LuongPhucaps)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (phucap == null)
            {
                return NotFound();
            }

            GetData();
            return View(phucap);
        }
        // Hàm kiểm tra tồn tại
        private bool PhucapExists(int id)
        {
            return _context.Phucaps.Any(e => e.Id == id);
        }









        public async Task<IActionResult> XemQT(int page = 1, int pageSize = 10)
        {
            var totalItems = await _context.Quoctiches.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            //return View(await applicationDbContext.ToListAsync());
            //return View(nhanhangs);
            return View(await _context.Quoctiches.Skip((page - 1) * pageSize)
                                .Take(pageSize).ToListAsync());
        }
        public async Task<IActionResult> TimKiemQT(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Quoctich> quoctichs;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Quoctiches
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                // Lọc theo từ khóa
                query = query.Where(qt => qt.TenQt.Contains(TuKhoa));
                totalItems = await query.CountAsync();
                quoctichs = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }
            else
            {
                // Không lọc, lấy tất cả
                totalItems = await query.CountAsync();
                quoctichs = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(quoctichs);
        }
        // GET: Quoctichs/Delete/5
        public async Task<IActionResult> XoaQT(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quoctich = await _context.Quoctiches
                .FirstOrDefaultAsync(m => m.Id == id);
            if (quoctich == null)
            {
                return NotFound();
            }

            GetData();
            return View(quoctich);
        }

        // POST: Qu tưQuoctichs/Delete/5
        [HttpPost, ActionName("XoaQT")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaQT(int id)
        {
            var quoctich = await _context.Quoctiches.FindAsync(id);
            if (quoctich != null)
            {
                _context.Quoctiches.Remove(quoctich);
            }

            TempData["XoaQTThanhCong"] = "Xóa quốc tịch thành công!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemQT));
        }

        // GET: Quoctichs/Edit/5
        public async Task<IActionResult> SuaQT(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quoctich = await _context.Quoctiches.FindAsync(id);
            if (quoctich == null)
            {
                return NotFound();
            }
            GetData();
            return View(quoctich);
        }

        // POST: Quoctichs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaQT(int id, [Bind("Id,TenQt")] Quoctich quoctich)
        {
            if (id != quoctich.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(quoctich);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!QuoctichExists(quoctich.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuaQTThanhCong"] = "Sửa thông tin quốc tịch thành công!";
                return RedirectToAction(nameof(XemQT));
            }
            GetData();
            return View(quoctich);
        }

        // GET: Quoctichs/Create
        public IActionResult ThemQT()
        {
            GetData();
            return View();
        }

        // POST: Quoctichs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemQT([Bind("Id,TenQt")] Quoctich quoctich)
        {
            if (ModelState.IsValid)
            {
                TempData["ThemQTThanhCong"] = "Thêm quốc tịch thành công!";
                _context.Add(quoctich);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(XemQT));
            }

            GetData();
            return View(quoctich);
        }

        // Hàm kiểm tra tồn tại
        private bool QuoctichExists(int id)
        {
            return _context.Quoctiches.Any(e => e.Id == id);
        }







        public async Task<IActionResult> XemTT(int page = 1, int pageSize = 10)
        {
            var totalItems = await _context.Trangthais.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            return View(await _context.Trangthais.Skip((page - 1) * pageSize)
                                .Take(pageSize).ToListAsync());
        }
        public async Task<IActionResult> TimKiemTT(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Trangthai> trangthais;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Trangthais
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                // Lọc theo từ khóa
                query = query.Where(tt => tt.TrangThai1.Contains(TuKhoa));
                totalItems = await query.CountAsync();
                trangthais = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }
            else
            {
                // Không lọc, lấy tất cả
                totalItems = await query.CountAsync();
                trangthais = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(trangthais);
        }
        // GET: Trangthais/Delete/5
        public async Task<IActionResult> XoaTT(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trangthai = await _context.Trangthais
                .FirstOrDefaultAsync(m => m.Id == id);
            if (trangthai == null)
            {
                return NotFound();
            }

            GetData();
            return View(trangthai);
        }

        // POST: Trangthais/Delete/5
        [HttpPost, ActionName("XoaTT")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaTT(int id)
        {
            var trangthai = await _context.Trangthais.FindAsync(id);
            if (trangthai != null)
            {
                _context.Trangthais.Remove(trangthai);
            }

            TempData["XoaTTThanhCong"] = "Xóa trạng thái thành công!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemTT));
        }

        // GET: Trangthais/Edit/5
        public async Task<IActionResult> SuaTT(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trangthai = await _context.Trangthais.FindAsync(id);
            if (trangthai == null)
            {
                return NotFound();
            }
            GetData();
            return View(trangthai);
        }

        // POST: Trangthais/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaTT(int id, [Bind("Id,TrangThai1")] Trangthai trangthai)
        {
            if (id != trangthai.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trangthai);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TrangthaiExists(trangthai.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuaTTThanhCong"] = "Sửa thông tin trạng thái thành công!";
                return RedirectToAction(nameof(XemTT));
            }
            GetData();
            return View(trangthai);
        }

        // GET: Trangthais/Create
        public IActionResult ThemTT()
        {
            GetData();
            return View();
        }

        // POST: Trangthais/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemTT([Bind("Id,TrangThai1")] Trangthai trangthai)
        {
            if (ModelState.IsValid)
            {
                TempData["ThemTTThanhCong"] = "Thêm trạng thái thành công!";
                _context.Add(trangthai);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(XemTT));
            }

            GetData();
            return View(trangthai);
        }

        // Hàm kiểm tra tồn tại
        private bool TrangthaiExists(int id)
        {
            return _context.Trangthais.Any(e => e.Id == id);
        }







        public async Task<IActionResult> XemTD(int page = 1, int pageSize = 10)
        {
            var totalItems = await _context.Trinhdos.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            return View(await _context.Trinhdos.Skip((page - 1) * pageSize)
                                .Take(pageSize).ToListAsync());
        }
        public async Task<IActionResult> TimKiemTD(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Trinhdo> trinhdos;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Trinhdos
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                // Lọc theo từ khóa
                query = query.Where(td => td.TenTd.Contains(TuKhoa));
                totalItems = await query.CountAsync();
                trinhdos = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }
            else
            {
                // Không lọc, lấy tất cả
                totalItems = await query.CountAsync();
                trinhdos = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(trinhdos);
        }
        // GET: Trinhdos/Delete/5
        public async Task<IActionResult> XoaTD(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trinhdo = await _context.Trinhdos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (trinhdo == null)
            {
                return NotFound();
            }

            GetData();
            return View(trinhdo);
        }

        // POST: Trinhdos/Delete/5
        [HttpPost, ActionName("XoaTD")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaTD(int id)
        {
            var trinhdo = await _context.Trinhdos.FindAsync(id);
            if (trinhdo != null)
            {
                _context.Trinhdos.Remove(trinhdo);
            }

            TempData["XoaTDThanhCong"] = "Xóa trình độ thành công!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemTD));
        }

        // GET: Trinhdos/Edit/5
        public async Task<IActionResult> SuaTD(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trinhdo = await _context.Trinhdos.FindAsync(id);
            if (trinhdo == null)
            {
                return NotFound();
            }
            GetData();
            return View(trinhdo);
        }

        // POST: Trinhdos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaTD(int id, [Bind("Id,TenTd")] Trinhdo trinhdo)
        {
            if (id != trinhdo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trinhdo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TrinhdoExists(trinhdo.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuaTDThanhCong"] = "Sửa thông tin trình độ thành công!";
                return RedirectToAction(nameof(XemTD));
            }
            GetData();
            return View(trinhdo);
        }

        // GET: Trinhdos/Create
        public IActionResult ThemTD()
        {
            GetData();
            return View();
        }

        // POST: Trinhdos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemTD([Bind("Id,TenTd")] Trinhdo trinhdo)
        {
            if (ModelState.IsValid)
            {
                TempData["ThemTDThanhCong"] = "Thêm trình độ thành công!";
                _context.Add(trinhdo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(XemTD));
            }

            GetData();
            return View(trinhdo);
        }

        // Hàm kiểm tra tồn tại
        private bool TrinhdoExists(int id)
        {
            return _context.Trinhdos.Any(e => e.Id == id);
        }







        public async Task<IActionResult> XemQuyen(int page = 1, int pageSize = 10)
        {
            var totalItems = await _context.Quyens.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            return View(await _context.Quyens.Skip((page - 1) * pageSize)
                                .Take(pageSize).ToListAsync());
        }
        public async Task<IActionResult> TimKiemQuyen(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Quyen> quyens;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Quyens
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                // Lọc theo từ khóa
                query = query.Where(q => q.Quyen1.Contains(TuKhoa));
                totalItems = await query.CountAsync();
                quyens = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }
            else
            {
                // Không lọc, lấy tất cả
                totalItems = await query.CountAsync();
                quyens = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(quyens);
        }
        // GET: Quyens/Delete/5
        public async Task<IActionResult> XoaQuyen(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quyen = await _context.Quyens
                .FirstOrDefaultAsync(m => m.Id == id);
            if (quyen == null)
            {
                return NotFound();
            }

            GetData();
            return View(quyen);
        }

        // POST: Quyens/Delete/5
        [HttpPost, ActionName("XoaQuyen")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaQuyen(int id)
        {
            var quyen = await _context.Quyens.FindAsync(id);
            if (quyen != null)
            {
                _context.Quyens.Remove(quyen);
            }

            TempData["XoaQuyenThanhCong"] = "Xóa quyền thành công!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemQuyen));
        }

        // GET: Quyens/Edit/5
        public async Task<IActionResult> SuaQuyen(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quyen = await _context.Quyens.FindAsync(id);
            if (quyen == null)
            {
                return NotFound();
            }
            GetData();
            return View(quyen);
        }

        // POST: Quyens/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaQuyen(int id, [Bind("Id,Quyen1")] Quyen quyen)
        {
            if (id != quyen.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(quyen);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!QuyenExists(quyen.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuaQuyenThanhCong"] = "Sửa thông tin quyền thành công!";
                return RedirectToAction(nameof(XemQuyen));
            }
            GetData();
            return View(quyen);
        }

        // GET: Quyens/Create
        public IActionResult ThemQuyen()
        {
            GetData();
            return View();
        }

        // POST: Quyens/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemQuyen([Bind("Id,Quyen1")] Quyen quyen)
        {
            if (ModelState.IsValid)
            {
                TempData["ThemQuyenThanhCong"] = "Thêm quyền thành công!";
                _context.Add(quyen);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(XemQuyen));
            }

            GetData();
            return View(quyen);
        }

        // Hàm kiểm tra tồn tại
        private bool QuyenExists(int id)
        {
            return _context.Quyens.Any(e => e.Id == id);
        }









        public async Task<IActionResult> XemBC(int page = 1, int pageSize = 10)
        {
            var totalItems = await _context.Bangcaps.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            return View(await _context.Bangcaps.Skip((page - 1) * pageSize)
                                .Take(pageSize).ToListAsync());
        }
        public async Task<IActionResult> TimKiemBC(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            List<Bangcap> bangcaps;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Bangcaps
                .AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
            {
                // Lọc theo từ khóa
                query = query.Where(bc => bc.TenBc.Contains(TuKhoa));
                totalItems = await query.CountAsync();
                bangcaps = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }
            else
            {
                // Không lọc, lấy tất cả
                totalItems = await query.CountAsync();
                bangcaps = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                ViewBag.sotukhoa = totalItems;
            }

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(bangcaps);
        }
        // GET: Bangcaps/Create
        public IActionResult ThemBC()
        {
            GetData();
            return View();
        }

        // POST: Bangcaps/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemBC([Bind("Id,TenBc")] Bangcap bangcap)
        {
            if (ModelState.IsValid)
            {
                TempData["ThemBCThanhCong"] = "Thêm bằng cấp thành công!";
                _context.Add(bangcap);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(XemBC));
            }

            GetData();
            return View(bangcap);
        }

        // GET: Bangcaps/Delete/5
        public async Task<IActionResult> XoaBC(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bangcap = await _context.Bangcaps
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bangcap == null)
            {
                return NotFound();
            }

            GetData();
            return View(bangcap);
        }

        // POST: Bangcaps/Delete/5
        [HttpPost, ActionName("XoaBC")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaBC(int id)
        {
            var bangcap = await _context.Bangcaps.FindAsync(id);
            if (bangcap != null)
            {
                _context.Bangcaps.Remove(bangcap);
            }

            TempData["XoaBCThanhCong"] = "Xóa bằng cấp thành công!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemBC));
        }

        // GET: Bangcaps/Edit/5
        public async Task<IActionResult> SuaBC(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bangcap = await _context.Bangcaps.FindAsync(id);
            if (bangcap == null)
            {
                return NotFound();
            }
            GetData();
            return View(bangcap);
        }

        // POST: Bangcaps/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaBC(int id, [Bind("Id,TenBc")] Bangcap bangcap)
        {
            if (id != bangcap.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bangcap);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BangcapExists(bangcap.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuaBCThanhCong"] = "Sửa thông tin bằng cấp thành công!";
                return RedirectToAction(nameof(XemBC));
            }
            GetData();
            return View(bangcap);
        }

        // Hàm kiểm tra tồn tại
        private bool BangcapExists(int id)
        {
            return _context.Bangcaps.Any(e => e.Id == id);
        }









        public async Task<IActionResult> XemNP(int page = 1, int pageSize = 10)
        {
            ViewBag.tongsonghiphep = _context.Nghipheps
                .Include(n => n.IdnhanVienNavigation)
                .Count();
            var applicationDbContext = _context.Nghipheps.Include(n => n.IdnhanVienNavigation)
                .Skip((page - 1) * pageSize)  // Bỏ qua các trang trước
                .Take(pageSize);
            var totalItems = await _context.Nguoidungs.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            return View(await applicationDbContext.ToListAsync());
        }

        public async Task<IActionResult> TimKiemNP(string TuKhoa = "", DateOnly? Ngay = null, int page = 1, int pageSize = 10)
        {
            List<Nghiphep> nghipheps;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Nghipheps
                .Include(n => n.IdnhanVienNavigation)
                .AsQueryable();

            ViewBag.tongsonghiphep = _context.Nghipheps
                .Include(n => n.IdnhanVienNavigation)
                .Count();

            // Lọc theo từ khóa nếu có
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(p => p.LyDo.Contains(TuKhoa) || p.IdnhanVienNavigation.MaNv.Contains(TuKhoa));
                ViewBag.sotukhoa = await query.CountAsync();
            }

            // Lọc theo ngày nếu có
            if (Ngay.HasValue)
            {
                query = query.Where(p => p.NgayNghi == Ngay.Value);
                ViewBag.sotukhoangay = await query.CountAsync();
            }

            // Tính tổng số bản ghi và phân trang
            totalItems = await query.CountAsync();
            nghipheps = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            ViewBag.sotukhoa = totalItems;
            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;
            ViewBag.ngay = Ngay; // Lưu giá trị ngày để hiển thị lại trên giao diện

            GetData();
            return View(nghipheps);
        }
        public async Task<IActionResult> LocNPTheoTT(int trangThaiFilter = -1, int page = 1, int pageSize = 10)
        {
            // Truy vấn cơ bản với Include để tải navigation properties
            var query = _context.Nghipheps
                .Include(n => n.IdnhanVienNavigation)
                .AsQueryable();

            ViewBag.tongsonghiphep = _context.Nghipheps
                .Include(n => n.IdnhanVienNavigation)
                .Count();

            // Lọc theo trạng thái nếu trangThaiFilter hợp lệ (khác -1)
            if (trangThaiFilter != -1)
            {
                query = query.Where(n => n.TinhTrang == trangThaiFilter);
            }

            // Tính tổng số bản ghi sau khi lọc
            int totalItems = await query.CountAsync();

            // Áp dụng phân trang
            var nghipheps = await query
                .Skip((page - 1) * pageSize) // Bỏ qua các bản ghi của trang trước
                .Take(pageSize)              // Lấy số bản ghi theo pageSize
                .ToListAsync();

            // Tính tổng số trang
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.TrangThaiFilter = trangThaiFilter;

            GetData();
            return View(nghipheps);
        }
        public async Task<IActionResult> DuyetNP(int? id)
        {
            // Tìm khách hàng theo email
            var nghiphep = await _context.Nghipheps
                .Include(h => h.IdnhanVienNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);

            nghiphep.TinhTrang = 2;

            if (ModelState.IsValid)
            {
                _context.Update(nghiphep);
                await _context.SaveChangesAsync();
                TempData["DuyetNP"] = "Nghỉ phép đã được duyệt!";
            }

            // Chuyển hướng về trang thông tin khách hàng
            return RedirectToAction(nameof(XemNP));
        }

        public async Task<IActionResult> KhongDuyetNP(int? id)
        {
            // Tìm khách hàng theo email
            var nghiphep = await _context.Nghipheps
                .Include(h => h.IdnhanVienNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);

            nghiphep.TinhTrang = 3;

            if (ModelState.IsValid)
            {
                _context.Update(nghiphep);
                await _context.SaveChangesAsync();
                TempData["KhongDuyetNP"] = "Nghỉ phép không được duyệt!";
            }

            // Chuyển hướng về trang thông tin khách hàng
            return RedirectToAction(nameof(XemNP));
        }
        // GET: Nguoidungs
        public async Task<IActionResult> XemNPCaNhan(int page = 1, int pageSize = 10)
        {
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();
            ViewBag.tongsonp = _context.Nghipheps
                .Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .Count();
            var applicationDbContext = _context.Nghipheps.Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .Skip((page - 1) * pageSize)  // Bỏ qua các trang trước
                .Take(pageSize);
            var totalItems = await _context.Nguoidungs.CountAsync();
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            GetData();
            return View(await applicationDbContext.ToListAsync());
        }
        public async Task<IActionResult> TimKiemNPCaNhan(string TuKhoa = "", DateOnly? Ngay = null, int page = 1, int pageSize = 10)
        {
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();

            List<Nghiphep> nghipheps;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Nghipheps
                .Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .AsQueryable();

            ViewBag.tongsonp = _context.Nghipheps
                .Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .Count();

            // Lọc theo từ khóa nếu có
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(p => p.LyDo.Contains(TuKhoa));
                ViewBag.sotukhoa = await query.CountAsync();
            }

            // Lọc theo ngày nếu có
            if (Ngay.HasValue)
            {
                query = query.Where(p => p.NgayNghi == Ngay.Value);
                ViewBag.sotukhoangay = await query.CountAsync();
            }

            // Tính tổng số bản ghi và phân trang
            totalItems = await query.CountAsync();
            nghipheps = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            ViewBag.sotukhoa = totalItems;

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;
            ViewBag.ngay = Ngay; // Lưu giá trị ngày để hiển thị lại trên giao diện

            GetData();
            return View(nghipheps);
        }
        public async Task<IActionResult> LocNPTheoTTCaNhan(int trangThaiFilter = -1, int page = 1, int pageSize = 10)
        {
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();
            // Truy vấn cơ bản với Include để tải navigation properties
            var query = _context.Nghipheps
                .Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .AsQueryable();

            ViewBag.tongsonp = _context.Nghipheps
                .Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .Count();
            // Lọc theo trạng thái nếu trangThaiFilter hợp lệ (khác -1)
            if (trangThaiFilter != -1)
            {
                query = query.Where(n => n.TinhTrang == trangThaiFilter);
            }

            // Tính tổng số bản ghi sau khi lọc
            int totalItems = await query.CountAsync();

            // Áp dụng phân trang
            var nghipheps = await query
                .Skip((page - 1) * pageSize) // Bỏ qua các bản ghi của trang trước
                .Take(pageSize)              // Lấy số bản ghi theo pageSize
                .ToListAsync();

            // Tính tổng số trang
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.TrangThaiFilter = trangThaiFilter;

            GetData();
            return View(nghipheps);
        }
        // GET: Nghiphep/Create
        public IActionResult ThemNghiPhep()
        {
            ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen");

            GetData();
            return View();
        }

        // POST: Nghiphep/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemNghiPhep([Bind("Id,LyDo,TinhTrang,NgayNghi,NgayXinPhep,IdnhanVien")] Nghiphep nghiphep)
        {
            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();
            ViewBag.nvhientai = idnv;
            //if (ModelState.IsValid)
            //{
            if (nghiphep.NgayNghi < currentDate)
            {
                TempData["DangKyNPCaNhanTB"] = "Ngày đăng ký nghỉ không hợp lệ!";
                ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", nghiphep.IdnhanVien);
                GetData();
                return View(nghiphep);
            }
            nghiphep.IdnhanVien = ViewBag.nvhientai;
            _context.Add(nghiphep);
            await _context.SaveChangesAsync();
            TempData["DangKyNPCaNhan"] = "Đăng ký nghỉ phép thành công!";
            return RedirectToAction(nameof(XemNPCaNhan));
            //}
        }
        public async Task<IActionResult> SuaNPCaNhan(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nghiphep = await _context.Nghipheps.FindAsync(id);
            if (nghiphep == null)
            {
                return NotFound();
            }
            ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", nghiphep.IdnhanVien);
            GetData();
            return View(nghiphep);
        }

        // POST: Nghipheps/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaNPCaNhan(int id, [Bind("Id,LyDo,TinhTrang,NgayNghi,NgayXinPhep,IdnhanVien")] Nghiphep nghiphep)
        {
            if (id != nghiphep.Id)
            {
                return NotFound();
            }

            //if (ModelState.IsValid)
            //{
            try
            {
                _context.Update(nghiphep);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NghiphepExists(nghiphep.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            TempData["SuaNPCaNhan"] = "Sửa thông tin đăng ký nghỉ phép thành công!";
            return RedirectToAction(nameof(XemNPCaNhan));
            //}
            ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", nghiphep.IdnhanVien);
            GetData();
            return View(nghiphep);
        }
        public async Task<IActionResult> XoaNPCaNhan(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nghiphep = await _context.Nghipheps
                .Include(n => n.IdnhanVienNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nghiphep == null)
            {
                return NotFound();
            }

            GetData();
            return View(nghiphep);
        }

        // POST: Nguoidungs/Delete/5
        [HttpPost, ActionName("XoaNPCaNhan")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaNPCaNhan(int id)
        {
            var nghiphep = await _context.Nghipheps.FindAsync(id);
            if (nghiphep != null)
            {
                TempData["XoaNPCaNhan"] = "Xóa đăng ký nghỉ phép thành công!";
                _context.Nghipheps.Remove(nghiphep);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(XemNPCaNhan));
        }
        // Hàm kiểm tra tồn tại
        private bool NghiphepExists(int id)
        {
            return _context.Nghipheps.Any(e => e.Id == id);
        }









        // Action để xem danh sách nhóm (tùy chọn)
        public IActionResult XemNhom(int page = 1, int pageSize = 10)
        {
            var nhoms = _context.Nhoms.Include(n => n.IdnhanViens).ToList();
            // Tính tổng số mục
            int totalItems = nhoms.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Lấy dữ liệu cho trang hiện tại
            var pagedNhoms = nhoms
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.PageSize = pageSize;
            GetData();
            return View(pagedNhoms);
        }
        // Action để xem danh sách nhóm (tùy chọn)
        public IActionResult XemNhomCaNhan(int page = 1, int pageSize = 10)
        {
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();
            ViewBag.tongsonhomcn = _context.Nhoms
                .Include(n => n.IdnhanViens)
                .Where(n => n.IdnhanViens.Any(nv => nv.Id == idnv))
                .Count();
            var nhoms = _context.Nhoms
                .Include(n => n.IdnhanViens)
                .Where(n => n.IdnhanViens.Any(nv => nv.Id == idnv))
                .ToList();
            // Tính tổng số mục
            int totalItems = nhoms.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Lấy dữ liệu cho trang hiện tại
            var pagedNhoms = nhoms
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.PageSize = pageSize;
            GetData();
            return View(pagedNhoms);
        }// Action để xem danh sách nhóm (tùy chọn)
        public IActionResult TimKiemNhomCaNhan(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();
            ViewBag.tongsonhomcn = _context.Nhoms
                .Include(n => n.IdnhanViens)
                .Where(n => n.IdnhanViens.Any(nv => nv.Id == idnv))
                .Count();
            var nhoms = _context.Nhoms
        .Include(n => n.IdnhanViens)
                .Where(n => n.IdnhanViens.Any(nv => nv.Id == idnv))
        .AsQueryable();
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                nhoms = nhoms.Where(n => n.MoTa.Contains(TuKhoa) || n.IdnhanViens.Any(nv => nv.HoTen.Contains(TuKhoa)));
                ViewBag.sotukhoa = nhoms.Count();
            }
            // Tính tổng số mục
            int totalItems = nhoms.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Lấy dữ liệu cho trang hiện tại
            var pagedNhoms = nhoms
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            ViewBag.sotukhoa = totalItems;

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.tukhoa = TuKhoa;
            GetData();
            return View(pagedNhoms);
        }
        public async Task<IActionResult> TimKiemNhom(string TuKhoa = "", int page = 1, int pageSize = 10)
        {
            var nhoms = _context.Nhoms
        .Include(n => n.IdnhanViens)
        .AsQueryable();

            // Nếu có từ khóa tìm kiếm, lọc theo MoTa
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                nhoms = nhoms.Where(n => n.MoTa.Contains(TuKhoa) || n.IdnhanViens.Any(nv => nv.HoTen.Contains(TuKhoa)));
                ViewBag.sotukhoa = await nhoms.CountAsync();
            }
            // Tính tổng số mục
            int totalItems = await nhoms.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Lấy dữ liệu cho trang hiện tại
            var pagedNhoms = await nhoms
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            ViewBag.sotukhoa = totalItems;

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.tukhoa = TuKhoa;

            GetData();
            return View(pagedNhoms);
        }
        public IActionResult ThemNhom()
        {
            var model = new NhomViewModel();
            ViewBag.IdNhanVien = new MultiSelectList(_context.Nhanviens, "Id", "HoTen");
            GetData();
            return View(model);
        }
        // POST: Nghiphep/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemNhom(NhomViewModel model)
        {
            //if (ModelState.IsValid)
            //{
            // Tạo mới nhóm
            var nhom = new Nhom
            {
                MoTa = model.MoTa,
                IdnhanViens = new List<Nhanvien>()
            };
            // Thêm các nhân viên được chọn vào nhóm
            if (model.SelectedNhanVienIds != null && model.SelectedNhanVienIds.Any())
            {
                var selectedNhanViens = await _context.Nhanviens
                    .Where(nv => model.SelectedNhanVienIds.Contains(nv.Id))
                    .ToListAsync();

                foreach (var nhanvien in selectedNhanViens)
                {
                    nhom.IdnhanViens.Add(nhanvien);
                }
            }

            // Lưu vào database
            _context.Nhoms.Add(nhom);
            await _context.SaveChangesAsync();

            TempData["DangKyNhom"] = "Thêm nhóm thành công!";
            return RedirectToAction(nameof(XemNhom)); // Giả sử bạn có action XemNhom
                                                      //}

            // Nếu ModelState không valid, trả lại view với dữ liệu đã nhập
            ViewBag.NhanVienList = new MultiSelectList(_context.Nhanviens, "Id", "HoTen", model.SelectedNhanVienIds);
            GetData();
            return View(model);
        }

        // GET: SuaNhom
        public IActionResult SuaNhom(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhom = _context.Nhoms
                .Include(n => n.IdnhanViens)
                .FirstOrDefault(n => n.Id == id);

            if (nhom == null)
            {
                return NotFound();
            }

            // Chuyển dữ liệu từ Nhom sang NhomViewModel
            var model = new NhomViewModel
            {
                Id = nhom.Id,
                MoTa = nhom.MoTa,
                SelectedNhanVienIds = nhom.IdnhanViens.Select(nv => nv.Id).ToArray()
            };

            ViewBag.IdNhanVien = new MultiSelectList(_context.Nhanviens, "Id", "HoTen", model.SelectedNhanVienIds);
            GetData();
            return View(model);
        }

        // POST: SuaNhom
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaNhom(int id, NhomViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            //if (ModelState.IsValid)
            //{
            try
            {
                // Tìm nhóm cần sửa
                var nhom = await _context.Nhoms
                    .Include(n => n.IdnhanViens)
                    .FirstOrDefaultAsync(n => n.Id == id);

                if (nhom == null)
                {
                    return NotFound();
                }

                // Cập nhật thông tin cơ bản
                nhom.MoTa = model.MoTa;

                // Xóa các nhân viên cũ trong nhóm
                nhom.IdnhanViens.Clear();

                // Thêm lại các nhân viên được chọn
                if (model.SelectedNhanVienIds != null && model.SelectedNhanVienIds.Any())
                {
                    var selectedNhanViens = await _context.Nhanviens
                        .Where(nv => model.SelectedNhanVienIds.Contains(nv.Id))
                        .ToListAsync();
                    foreach (var nhanvien in selectedNhanViens)
                    {
                        nhom.IdnhanViens.Add(nhanvien);
                    }
                }

                // Lưu thay đổi
                _context.Update(nhom);
                await _context.SaveChangesAsync();

                TempData["SuaNhom"] = "Cập nhật nhóm thành công!";
                return RedirectToAction(nameof(XemNhom));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Nhoms.Any(n => n.Id == id))
                {
                    return NotFound();
                }
                throw;
            }
            //}

            // Nếu ModelState không valid, hiển thị lại form
            ViewBag.IdNhanVien = new MultiSelectList(_context.Nhanviens, "Id", "HoTen", model.SelectedNhanVienIds);
            GetData();
            return View(model);
        }

        // GET: XoaNhom
        public IActionResult XoaNhom(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhom = _context.Nhoms
                .Include(n => n.IdnhanViens)
                .FirstOrDefault(n => n.Id == id);

            if (nhom == null)
            {
                return NotFound();
            }

            GetData();
            return View(nhom); // Truyền trực tiếp Nhom để hiển thị thông tin xác nhận
        }

        [HttpPost, ActionName("XoaNhom")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaNhom(int id)
        {
            var nhom = await _context.Nhoms
        .Include(n => n.IdnhanViens)
        .FirstOrDefaultAsync(n => n.Id == id);

            if (nhom == null)
            {
                return NotFound();
            }
            //Kiểm tra xem có bản ghi nào trong CONGTAC tham chiếu đến IDNhom không
            var coCongTacLienQuan = await _context.Congtacs
    .AnyAsync(ct => ct.Idnhoms.Any(n => n.Id == id));
            if (coCongTacLienQuan)
            {
                TempData["LoiXoaNhom"] = "Không thể xóa nhóm vì vẫn còn công tác liên quan!";
                return RedirectToAction(nameof(XemNhom));
            }
            // Xóa thủ công các bản ghi trong bảng trung gian
            nhom.IdnhanViens.Clear(); // Xóa tất cả liên kết với nhân viên
            _context.Nhoms.Remove(nhom); // Sau đó xóa Nhom

            await _context.SaveChangesAsync();

            TempData["XoaNhom"] = "Xóa nhóm thành công!";
            return RedirectToAction(nameof(XemNhom));
        }








        // GET: Hiển thị danh sách công tác
        // GET: Hiển thị danh sách công tác

        public async Task<IActionResult> XemCongTac(int pageNumber = 1, int pageSize = 10)
        {
            var congTacQuery = _context.Congtacs
        .Include(ct => ct.IdnhanViens) // Lấy thông tin nhân viên
        .Include(ct => ct.Idnhoms)     // Lấy thông tin nhóm
        .AsQueryable();

            var totalRecords = await congTacQuery.CountAsync();

            var congTacs = await congTacQuery
                .OrderBy(ct => ct.NgayBd)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var congTacList = congTacs.Select(ct => new CongTacViewModel
            {
                Id = ct.Id,
                NgayBd = ct.NgayBd,
                NgayKt = ct.NgayKt,
                DiaDiem = ct.DiaDiem,
                MucDich = ct.MucDich,
                TrangThai = ct.TrangThai,
                NhanViens = ct.IdnhanViens.ToList(), // Truyền danh sách nhân viên đầy đủ
                Nhoms = ct.Idnhoms.ToList()          // Truyền danh sách nhóm đầy đủ
            }).ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalRecords;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.TongSoCongTac = totalRecords;

            GetData();
            return View(congTacList); // Trả về IEnumerable<CongTacViewModel>
        }
        public async Task<IActionResult> XemCongTacCaNhan(int pageNumber = 1, int pageSize = 10)
        {
            // Lấy tên đăng nhập từ Session
            var ndhientai = HttpContext.Session.GetString("nguoidung");
            if (string.IsNullOrEmpty(ndhientai))
            {
                return RedirectToAction("Login"); // Chuyển hướng nếu chưa đăng nhập
            }

            // Lấy ID nhân viên từ bảng NGUOIDUNG
            var idnv = await _context.Nguoidungs
                .Where(n => n.TenDn == ndhientai)
                .Select(n => n.IdnhanVienNavigation.Id)
                .FirstOrDefaultAsync();

            if (idnv == 0) // Kiểm tra nếu không tìm thấy nhân viên
            {
                TempData["Error"] = "Không tìm thấy thông tin nhân viên.";
                return RedirectToAction("Index");
            }

            // Lấy danh sách ID nhóm mà nhân viên tham gia
            var nhomIds = await _context.Nhoms
                .Where(n => n.IdnhanViens.Any(nv => nv.Id == idnv))
                .Select(n => n.Id)
                .ToListAsync();

            // Truy vấn công tác liên quan đến nhân viên hoặc nhóm
            var congTacQuery = _context.Congtacs
                .Where(ct => ct.IdnhanViens.Any(nv => nv.Id == idnv) || ct.Idnhoms.Any(n => nhomIds.Contains(n.Id)))
                .Include(ct => ct.IdnhanViens)
                .Include(ct => ct.Idnhoms);

            // Tổng số công tác
            var totalRecords = await congTacQuery.CountAsync();

            // Lấy danh sách công tác với phân trang
            var congTacs = await congTacQuery
                .OrderBy(ct => ct.NgayBd) // Sắp xếp theo ngày bắt đầu (có thể thay đổi)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Chuyển đổi sang CongTacViewModel
            var congTacList = congTacs.Select(ct => new CongTacViewModel
            {
                Id = ct.Id,
                NgayBd = ct.NgayBd ?? DateOnly.FromDateTime(DateTime.Today), // Giá trị mặc định nếu null
                NgayKt = ct.NgayKt ?? DateOnly.FromDateTime(DateTime.Today),
                DiaDiem = ct.DiaDiem ?? "Không xác định",
                MucDich = ct.MucDich ?? "Không xác định",
                TrangThai = (int)ct.TrangThai,
                NhanViens = ct.IdnhanViens.ToList(), // Truyền danh sách nhân viên đầy đủ
                Nhoms = ct.Idnhoms.ToList()          // Truyền danh sách nhóm đầy đủ
            }).ToList();

            // Truyền thông tin phân trang qua ViewBag
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalRecords;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.TongSoCongTacCaNhan = totalRecords; // Thay cho ViewBag.tongsocongtaccn

            GetData(); // Gọi hàm GetData()
            return View(congTacList);
        }
        public async Task<IActionResult> TimKiemCongTacCaNhan(string TuKhoa = "", DateOnly? NgayBD = null, DateOnly? NgayKT = null, int pageNumber = 1, int pageSize = 10)
        {
            // Chuẩn hóa từ khóa
            TuKhoa = TuKhoa?.Trim();

            // Lấy thông tin người dùng từ Session
            var ndHienTai = HttpContext.Session.GetString("nguoidung");
            if (string.IsNullOrEmpty(ndHienTai))
            {
                return RedirectToAction("Login"); // Chuyển hướng nếu chưa đăng nhập
            }

            // Lấy ID nhân viên từ bảng NGUOIDUNG
            var idNhanVien = await _context.Nguoidungs
                .Where(n => n.TenDn == ndHienTai)
                .Select(n => n.IdnhanVienNavigation.Id)
                .FirstOrDefaultAsync();

            if (idNhanVien == 0) // Kiểm tra nếu không tìm thấy nhân viên
            {
                TempData["Error"] = "Không tìm thấy thông tin nhân viên.";
                return RedirectToAction("Index");
            }

            // Lấy danh sách ID nhóm mà nhân viên tham gia
            var nhomIds = await _context.Nhoms
                .Where(n => n.IdnhanViens.Any(nv => nv.Id == idNhanVien))
                .Select(n => n.Id)
                .ToListAsync();

            // Truy vấn cơ bản cho công tác
            var congTacQuery = _context.Congtacs
                .Where(ct => ct.IdnhanViens.Any(nv => nv.Id == idNhanVien) || ct.Idnhoms.Any(n => nhomIds.Contains(n.Id)))
                .Include(ct => ct.IdnhanViens)
                .Include(ct => ct.Idnhoms)
                .AsQueryable();

            ViewBag.congtaccanhan = await congTacQuery.CountAsync();
            // Áp dụng bộ lọc tìm kiếm
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                congTacQuery = congTacQuery.Where(ct => ct.MucDich != null && ct.MucDich.Contains(TuKhoa));
            }

            if (NgayBD.HasValue)
            {
                congTacQuery = congTacQuery.Where(ct => ct.NgayBd >= NgayBD.Value);
            }

            if (NgayKT.HasValue)
            {
                congTacQuery = congTacQuery.Where(ct => ct.NgayKt <= NgayKT.Value);
            }

            // Tổng số bản ghi sau khi lọc
            var totalRecords = await congTacQuery.CountAsync();

            // Lấy danh sách công tác với phân trang
            var congTacs = await congTacQuery
                .OrderBy(ct => ct.NgayBd) // Sắp xếp theo ngày bắt đầu
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Chuyển đổi sang CongTacViewModel
            var congTacList = congTacs.Select(ct => new CongTacViewModel
            {
                Id = ct.Id,
                NgayBd = ct.NgayBd,  // Không gán mặc định
                NgayKt = ct.NgayKt,  // Không gán mặc định
                DiaDiem = ct.DiaDiem, // Không gán mặc định
                MucDich = ct.MucDich, // Không gán mặc định
                TrangThai = ct.TrangThai, // Không gán mặc định
                NhanViens = ct.IdnhanViens.ToList(), // Truyền danh sách nhân viên đầy đủ
                Nhoms = ct.Idnhoms.ToList()          // Truyền danh sách nhóm đầy đủ
            }).ToList();

            // Truyền thông tin phân trang và bộ lọc qua ViewBag
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalRecords;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.TuKhoa = TuKhoa;
            ViewBag.NgayBD = NgayBD;
            ViewBag.NgayKT = NgayKT;
            ViewBag.TongSoCongTacCaNhan = totalRecords;

            GetData(); // Gọi hàm GetData()
            return View(congTacList);
        }

        public async Task<IActionResult> LocCongTacTheoTTCaNhan(int trangThaiFilter = -1, int pageNumber = 1, int pageSize = 10)
        {
            // Lấy thông tin người dùng từ Session
            var ndHienTai = HttpContext.Session.GetString("nguoidung");
            if (string.IsNullOrEmpty(ndHienTai))
            {
                return RedirectToAction("Login");
            }

            // Lấy ID nhân viên từ bảng NGUOIDUNG
            var idNhanVien = await _context.Nguoidungs
                .Where(n => n.TenDn == ndHienTai)
                .Select(n => n.IdnhanVienNavigation.Id)
                .FirstOrDefaultAsync();

            if (idNhanVien == 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin nhân viên.";
                return RedirectToAction("Index");
            }

            // Lấy danh sách ID nhóm mà nhân viên tham gia
            var nhomIds = await _context.Nhoms
                .Where(n => n.IdnhanViens.Any(nv => nv.Id == idNhanVien))
                .Select(n => n.Id)
                .ToListAsync();

            // Truy vấn cơ bản cho công tác liên quan đến nhân viên hoặc nhóm
            var congTacQuery = _context.Congtacs
                .Where(ct => ct.IdnhanViens.Any(nv => nv.Id == idNhanVien) || ct.Idnhoms.Any(n => nhomIds.Contains(n.Id)))
                .Include(ct => ct.IdnhanViens)
                .Include(ct => ct.Idnhoms)
                .AsQueryable();

            ViewBag.congtaccanhan = await congTacQuery.CountAsync();

            // Áp dụng bộ lọc theo trạng thái nếu có
            if (trangThaiFilter != -1)
            {
                congTacQuery = congTacQuery.Where(ct => ct.TrangThai == trangThaiFilter);
            }

            // Tổng số bản ghi sau khi lọc
            var totalRecords = await congTacQuery.CountAsync();

            // Lấy danh sách công tác với phân trang
            var congTacs = await congTacQuery
                .OrderBy(ct => ct.NgayBd)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Chuyển đổi sang CongTacViewModel
            var congTacList = congTacs.Select(ct => new CongTacViewModel
            {
                Id = ct.Id,
                NgayBd = ct.NgayBd,  // Không gán mặc định
                NgayKt = ct.NgayKt,  // Không gán mặc định
                DiaDiem = ct.DiaDiem, // Không gán mặc định
                MucDich = ct.MucDich, // Không gán mặc định
                TrangThai = ct.TrangThai, // Không gán mặc định
                NhanViens = ct.IdnhanViens.ToList(), // Truyền danh sách nhân viên đầy đủ
                Nhoms = ct.Idnhoms.ToList()          // Truyền danh sách nhóm đầy đủ
            }).ToList();

            // Truyền thông tin phân trang qua ViewBag
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalRecords;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.TrangThaiFilter = trangThaiFilter;
            ViewBag.TongSoCongTacCaNhan = totalRecords;

            // Thông báo nếu không tìm thấy kết quả
            if (!congTacList.Any() && pageNumber == 1)
            {
                TempData["LocCongTac"] = "Không tìm thấy công tác nào với trạng thái này.";
            }

            GetData();
            return View(congTacList);
        }
        // GET: Hiển thị form thêm công tác
        public IActionResult ThemCongTac()
        {
            var model = new CongTacViewModel
            {
                NgayBd = DateOnly.FromDateTime(DateTime.Today), // Giá trị mặc định
                NgayKt = DateOnly.FromDateTime(DateTime.Today), // Giá trị mặc định
                TrangThai = 1 // Mặc định là "Đang thực hiện"
            };

            // Lấy danh sách nhân viên và nhóm để hiển thị trong dropdown/checklist
            ViewBag.NhanViens = _context.Nhanviens.ToList(); // Đổi tên để rõ ràng hơn
            ViewBag.Nhoms = _context.Nhoms.ToList();         // Đổi tên để rõ ràng hơn

            GetData();
            return View(model);
        }

        // POST: Xử lý thêm công tác
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemCongTac(CongTacViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.NhanViens = _context.Nhanviens.ToList();
                ViewBag.Nhoms = _context.Nhoms.ToList();
                GetData();
                return View(model);
            }

            var congTac = new Congtac
            {
                NgayBd = model.NgayBd,
                NgayKt = model.NgayKt,
                DiaDiem = model.DiaDiem,
                MucDich = model.MucDich,
                TrangThai = model.TrangThai,
                NgayTao = DateTime.Now
            };

            _context.Congtacs.Add(congTac);

            // Liên kết với nhân viên
            if (model.SelectedNhanVienIds != null && model.SelectedNhanVienIds.Any())
            {
                var nhanViens = await _context.Nhanviens
                    .Where(nv => model.SelectedNhanVienIds.Contains(nv.Id))
                    .ToListAsync();
                congTac.IdnhanViens = nhanViens; // Đúng với entity Congtac
            }
            else
            {
                congTac.IdnhanViens = new List<Nhanvien>();
            }

            // Liên kết với nhóm
            if (model.SelectedNhomIds != null && model.SelectedNhomIds.Any())
            {
                var nhoms = await _context.Nhoms
                    .Where(n => model.SelectedNhomIds.Contains(n.Id))
                    .ToListAsync();
                congTac.Idnhoms = nhoms; // Đúng với entity Congtac
            }
            else
            {
                congTac.Idnhoms = new List<Nhom>();
            }

            await _context.SaveChangesAsync();

            TempData["ThemCongTac"] = "Thêm công tác thành công!";
            return RedirectToAction("XemCongTac");
        }
        // GET: Hiển thị form tìm kiếm hoặc xử lý tìm kiếm công tác
        public async Task<IActionResult> TimKiemCongTac(string TuKhoa = "", DateOnly? NgayBD = null, DateOnly? NgayKT = null, int pageNumber = 1, int pageSize = 10)
        {
            // Chuẩn hóa từ khóa
            TuKhoa = TuKhoa?.Trim();

            // Truy vấn cơ bản từ database
            var congTacQuery = _context.Congtacs
                .Include(ct => ct.IdnhanViens) // Đảm bảo lấy thông tin nhân viên
                .Include(ct => ct.Idnhoms)     // Đảm bảo lấy thông tin nhóm
                .AsQueryable();

            ViewBag.congtac = await congTacQuery.CountAsync();
            // Áp dụng bộ lọc tìm kiếm
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                congTacQuery = congTacQuery.Where(ct => ct.MucDich != null && ct.MucDich.Contains(TuKhoa));
            }

            if (NgayBD.HasValue)
            {
                congTacQuery = congTacQuery.Where(ct => ct.NgayBd >= NgayBD.Value); // Tìm từ ngày bắt đầu trở đi
            }

            if (NgayKT.HasValue)
            {
                congTacQuery = congTacQuery.Where(ct => ct.NgayKt <= NgayKT.Value); // Tìm đến ngày kết thúc
            }

            // Tổng số bản ghi sau khi lọc
            var totalRecords = await congTacQuery.CountAsync();

            // Lấy danh sách công tác với phân trang
            var congTacs = await congTacQuery
                .OrderBy(ct => ct.NgayBd) // Sắp xếp theo ngày bắt đầu
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Chuyển đổi sang CongTacViewModel
            var congTacList = congTacs.Select(ct => new CongTacViewModel
            {
                Id = ct.Id,
                NgayBd = ct.NgayBd,
                NgayKt = ct.NgayKt,
                DiaDiem = ct.DiaDiem,
                MucDich = ct.MucDich,
                TrangThai = ct.TrangThai,
                NhanViens = ct.IdnhanViens.ToList(), // Truyền danh sách nhân viên đầy đủ
                Nhoms = ct.Idnhoms.ToList()          // Truyền danh sách nhóm đầy đủ
            }).ToList();

            // Truyền thông tin phân trang và bộ lọc qua ViewBag
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalRecords;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.TuKhoa = TuKhoa;
            ViewBag.NgayBD = NgayBD;
            ViewBag.NgayKT = NgayKT;
            ViewBag.TongSoCongTac = totalRecords; // Đồng nhất tên biến

            GetData(); // Gọi hàm GetData()
            return View(congTacList);
        }
        public async Task<IActionResult> LocCongTacTheoTT(int trangThaiFilter = -1, int pageNumber = 1, int pageSize = 10)
        {
            // Truy vấn cơ bản từ database
            var congTacQuery = _context.Congtacs
                .Include(ct => ct.IdnhanViens) // Đảm bảo lấy danh sách nhân viên
                .Include(ct => ct.Idnhoms)     // Đảm bảo lấy danh sách nhóm
                .AsQueryable();

            ViewBag.congtac = await congTacQuery.CountAsync();
            // Áp dụng bộ lọc theo trạng thái nếu có
            if (trangThaiFilter != -1)
            {
                congTacQuery = congTacQuery.Where(ct => ct.TrangThai == trangThaiFilter);
            }

            // Tổng số bản ghi sau khi lọc
            var totalRecords = await congTacQuery.CountAsync();

            // Lấy danh sách công tác với phân trang
            var congTacs = await congTacQuery
                .OrderBy(ct => ct.NgayBd) // Sắp xếp theo ngày bắt đầu
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Chuyển đổi sang CongTacViewModel
            var congTacList = congTacs.Select(ct => new CongTacViewModel
            {
                Id = ct.Id,
                NgayBd = ct.NgayBd,
                NgayKt = ct.NgayKt,
                DiaDiem = ct.DiaDiem,
                MucDich = ct.MucDich,
                TrangThai = ct.TrangThai,
                NhanViens = ct.IdnhanViens.ToList(), // Truyền danh sách nhân viên đầy đủ
                Nhoms = ct.Idnhoms.ToList()          // Truyền danh sách nhóm đầy đủ
            }).ToList();

            // Truyền thông tin phân trang qua ViewBag
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalRecords;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.TrangThaiFilter = trangThaiFilter;
            ViewBag.TongSoCongTac = totalRecords; // Thêm thông tin tổng số công tác

            // Thông báo nếu không tìm thấy kết quả
            if (!congTacList.Any() && pageNumber == 1)
            {
                TempData["LocCongTac"] = "Không tìm thấy công tác nào với trạng thái này.";
            }

            GetData(); // Gọi hàm GetData()
            return View(congTacList);
        }
        // GET: Hiển thị xác nhận xóa công tác
        public async Task<IActionResult> XoaCongTac(int? id)
        {
            var congTac = await _context.Congtacs
        .Include(ct => ct.IdnhanViens)
        .Include(ct => ct.Idnhoms)
        .FirstOrDefaultAsync(ct => ct.Id == id);

            if (congTac == null) return NotFound();

            var model = new CongTacViewModel
            {
                Id = congTac.Id,
                NgayBd = congTac.NgayBd,
                NgayKt = congTac.NgayKt,
                DiaDiem = congTac.DiaDiem,
                MucDich = congTac.MucDich,
                TrangThai = congTac.TrangThai,
                NhanViens = congTac.IdnhanViens.ToList(),
                Nhoms = congTac.Idnhoms.ToList()
            };

            GetData();
            return View(model); // Truyền CongTacViewModel
        }

        // POST: Xử lý xóa công tác
        [HttpPost, ActionName("XoaCongTac")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanXoaCongTac(int id)
        {
            var congTac = await _context.Congtacs
        .Include(ct => ct.IdnhanViens) // Lấy danh sách nhân viên liên quan
        .Include(ct => ct.Idnhoms)     // Lấy danh sách nhóm liên quan
        .FirstOrDefaultAsync(ct => ct.Id == id);

            if (congTac == null) return NotFound();

            // Xóa liên kết với nhân viên (bảng trung gian CongTacNhanVien)
            congTac.IdnhanViens.Clear();

            // Xóa liên kết với nhóm (nếu có bảng trung gian CongTacNhom)
            congTac.Idnhoms.Clear();

            // Xóa công tác
            _context.Congtacs.Remove(congTac);
            await _context.SaveChangesAsync();

            TempData["XoaCongTac"] = "Xóa công tác thành công!";
            return RedirectToAction("XemCongTac");
        }

        public async Task<IActionResult> SuaCongTac(int id)
        {
            var congTac = await _context.Congtacs
        .Include(ct => ct.IdnhanViens)
        .Include(ct => ct.Idnhoms)
        .FirstOrDefaultAsync(ct => ct.Id == id);

            if (congTac == null)
            {
                return NotFound();
            }

            var model = new CongTacViewModel
            {
                Id = congTac.Id,
                NgayBd = congTac.NgayBd ?? DateOnly.FromDateTime(DateTime.Today),
                NgayKt = congTac.NgayKt ?? DateOnly.FromDateTime(DateTime.Today),
                DiaDiem = congTac.DiaDiem,
                MucDich = congTac.MucDich,
                TrangThai = (int)congTac.TrangThai,
                SelectedNhanVienIds = congTac.IdnhanViens.Select(nv => nv.Id).ToList(),
                SelectedNhomIds = congTac.Idnhoms.Select(n => n.Id).ToList()
            };

            ViewBag.NhanViens1 = await _context.Nhanviens.ToListAsync();
            ViewBag.Nhoms1 = await _context.Nhoms.ToListAsync();

            GetData();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaCongTac(int id, CongTacViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.NhanViens = await _context.Nhanviens.ToListAsync();
                ViewBag.Nhoms = await _context.Nhoms.ToListAsync();
                GetData();
                return View(model);
            }

            var congTac = await _context.Congtacs
                .Include(ct => ct.IdnhanViens)
                .Include(ct => ct.Idnhoms)
                .FirstOrDefaultAsync(ct => ct.Id == id);

            if (congTac == null)
            {
                return NotFound();
            }

            // Cập nhật thông tin công tác
            congTac.NgayBd = model.NgayBd;
            congTac.NgayKt = model.NgayKt;
            congTac.DiaDiem = model.DiaDiem;
            congTac.MucDich = model.MucDich;
            congTac.TrangThai = model.TrangThai;

            // Cập nhật danh sách nhân viên
            var selectedNhanViens = model.SelectedNhanVienIds != null && model.SelectedNhanVienIds.Any()
                ? await _context.Nhanviens.Where(nv => model.SelectedNhanVienIds.Contains(nv.Id)).ToListAsync()
                : new List<Nhanvien>();
            congTac.IdnhanViens.Clear(); // Xóa các liên kết cũ
            congTac.IdnhanViens = selectedNhanViens;

            // Cập nhật danh sách nhóm
            var selectedNhoms = model.SelectedNhomIds != null && model.SelectedNhomIds.Any()
                ? await _context.Nhoms.Where(n => model.SelectedNhomIds.Contains(n.Id)).ToListAsync()
                : new List<Nhom>();
            congTac.Idnhoms.Clear(); // Xóa các liên kết cũ
            congTac.Idnhoms = selectedNhoms;

            await _context.SaveChangesAsync();

            TempData["SuaCongTac"] = "Sửa công tác thành công!";
            return RedirectToAction("XemCongTac");
        }








        //Xuất file Excel
        [HttpGet]
        public IActionResult ExportNhanVienExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("DanhSachNhanVien");

                // Lấy dữ liệu từ database
                var nhanViens = _context.Nhanviens
                    .Include(n => n.IdtrangThaiNavigation)
                    .Include(n => n.IdgioiTinhNavigation)
                    .Include(n => n.IdtrinhDoNavigation)
                    .Include(n => n.IddanTocNavigation)
                    .Include(n => n.IdphongBanNavigation)
                    .Include(n => n.IdchucVuNavigation)
                    .Include(n => n.IdbangCapNavigation)
                    .Include(n => n.IdchuyenMonNavigation)
                    .Include(n => n.IdquocTichNavigation)
                    .Include(n => n.IdtonGiaoNavigation)
                    .ToList();
                // Kiểm tra nếu không có dữ liệu
                if (!nhanViens.Any())
                {
                    TempData["XuatExcelTB"] = "Không có nhân viên nào trong danh sách";
                    return RedirectToAction("XemNV"); // Thay đổi action name theo controller của bạn
                }
                // Đặt tiêu đề cột
                string[] headers = new string[]
                {
                    "STT", "Mã NV", "Họ tên", "Ngày sinh", "Nơi sinh", "Điện thoại", "Email",
                    "Nguyên quán", "Hộ khẩu", "Thường trú", "Tạm trú", "CCCD", "Ngày cấp",
                    "Nơi cấp", "Hình ảnh", "Lương cơ bản", "Trạng thái", "Giới tính",
                    "Trình độ", "Dân tộc", "Phòng ban", "Chức vụ", "Bằng cấp",
                    "Chuyên môn", "Quốc tịch", "Tôn giáo"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }

                // Điền dữ liệu
                int row = 2;
                int stt = 1;
                foreach (var nv in nhanViens)
                {
                    worksheet.Cells[row, 1].Value = stt++;
                    worksheet.Cells[row, 2].Value = nv.MaNv;
                    worksheet.Cells[row, 3].Value = nv.HoTen;
                    worksheet.Cells[row, 4].Value = nv.NgaySinh?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 5].Value = nv.NoiSinh;
                    worksheet.Cells[row, 6].Value = nv.DienThoaiNv;
                    worksheet.Cells[row, 7].Value = nv.Email;
                    worksheet.Cells[row, 8].Value = nv.NguyenQuan;
                    worksheet.Cells[row, 9].Value = nv.HoKhau;
                    worksheet.Cells[row, 10].Value = nv.ThuongTru;
                    worksheet.Cells[row, 11].Value = nv.TamTru;
                    worksheet.Cells[row, 12].Value = nv.Cccd;
                    worksheet.Cells[row, 13].Value = nv.NgayCap?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 14].Value = nv.NoiCap;
                    worksheet.Cells[row, 15].Value = nv.HinhAnh;
                    worksheet.Cells[row, 16].Value = nv.LuongCoBan;
                    worksheet.Cells[row, 17].Value = nv.IdtrangThaiNavigation?.TrangThai1; // Tên trạng thái
                    worksheet.Cells[row, 18].Value = nv.IdgioiTinhNavigation?.GioiTinh1; // Tên giới tính
                    worksheet.Cells[row, 19].Value = nv.IdtrinhDoNavigation?.TenTd; // Tên trình độ
                    worksheet.Cells[row, 20].Value = nv.IddanTocNavigation?.TenDt; // Tên dân tộc
                    worksheet.Cells[row, 21].Value = nv.IdphongBanNavigation?.TenPb; // Tên phòng ban
                    worksheet.Cells[row, 22].Value = nv.IdchucVuNavigation?.TenCv; // Tên chức vụ
                    worksheet.Cells[row, 23].Value = nv.IdbangCapNavigation?.TenBc; // Tên bằng cấp
                    worksheet.Cells[row, 24].Value = nv.IdchuyenMonNavigation?.TenCm; // Tên chuyên môn
                    worksheet.Cells[row, 25].Value = nv.IdquocTichNavigation?.TenQt; // Tên quốc tịch
                    worksheet.Cells[row, 26].Value = nv.IdtonGiaoNavigation?.TenTg; // Tên tôn giáo

                    row++;
                }

                // Định dạng
                using (var range = worksheet.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                }

                // Tự động điều chỉnh độ rộng cột
                worksheet.Cells[1, 1, row - 1, headers.Length].AutoFitColumns();

                // Định dạng số tiền
                worksheet.Cells[2, 16, row - 1, 16].Style.Numberformat.Format = "#,##0";

                // Định dạng ngày tháng
                worksheet.Cells[2, 4, row - 1, 4].Style.Numberformat.Format = "dd/mm/yyyy";
                worksheet.Cells[2, 13, row - 1, 13].Style.Numberformat.Format = "dd/mm/yyyy";

                // Chuẩn bị file để tải về
                var stream = new MemoryStream(package.GetAsByteArray());
                string fileName = $"DanhSachNhanVien_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
        // Action xuất Excel tổng quát cho nhân viên theo 4 tiêu chí
        [HttpGet]
        public async Task<IActionResult> ExportExcelNhanVien(
            int? trangThai = null, // Lọc theo trạng thái nhân viên
            int? idPhongBan = null, // Lọc theo phòng ban
            int? idChucVu = null, // Lọc theo chức vụ
            int? idBangCap = null) // Lọc theo bằng cấp
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Lấy dữ liệu từ database
            var query = _context.Nhanviens
                .Include(n => n.IdtrangThaiNavigation)
                .Include(n => n.IdgioiTinhNavigation)
                .Include(n => n.IdtrinhDoNavigation)
                .Include(n => n.IddanTocNavigation)
                .Include(n => n.IdphongBanNavigation)
                .Include(n => n.IdchucVuNavigation)
                .Include(n => n.IdbangCapNavigation)
                .Include(n => n.IdchuyenMonNavigation)
                .Include(n => n.IdquocTichNavigation)
                .Include(n => n.IdtonGiaoNavigation)
                .AsQueryable();

            // Áp dụng các bộ lọc nếu có
            if (trangThai.HasValue)
            {
                query = query.Where(n => n.IdtrangThai == trangThai.Value);
            }
            if (idPhongBan.HasValue)
            {
                query = query.Where(n => n.IdphongBan == idPhongBan.Value);
            }
            if (idChucVu.HasValue)
            {
                query = query.Where(n => n.IdchucVu == idChucVu.Value);
            }
            if (idBangCap.HasValue)
            {
                query = query.Where(n => n.IdbangCap == idBangCap.Value);
            }

            var nhanViens = await query.ToListAsync();

            // Kiểm tra nếu không có dữ liệu khi áp dụng bộ lọc
            if (!nhanViens.Any() && (trangThai.HasValue || idPhongBan.HasValue || idChucVu.HasValue || idBangCap.HasValue))
            {
                string message = "Không có nhân viên nào thuộc ";
                if (trangThai.HasValue)
                {
                    var tenTrangThai = await _context.Trangthais
                        .Where(t => t.Id == trangThai.Value)
                        .Select(t => t.TrangThai1)
                        .FirstOrDefaultAsync() ?? trangThai.Value.ToString();
                    message += $"trạng thái '{tenTrangThai}'";
                }
                if (idPhongBan.HasValue)
                {
                    var tenPhongBan = await _context.Phongbans
                        .Where(pb => pb.Id == idPhongBan.Value)
                        .Select(pb => pb.TenPb)
                        .FirstOrDefaultAsync() ?? idPhongBan.Value.ToString();
                    message += (trangThai.HasValue ? " và " : "") + $"phòng ban '{tenPhongBan}'";
                }
                if (idChucVu.HasValue)
                {
                    var tenChucVu = await _context.Chucvus
                        .Where(cv => cv.Id == idChucVu.Value)
                        .Select(cv => cv.TenCv)
                        .FirstOrDefaultAsync() ?? idChucVu.Value.ToString();
                    message += (trangThai.HasValue || idPhongBan.HasValue ? " và " : "") + $"chức vụ '{tenChucVu}'";
                }
                if (idBangCap.HasValue)
                {
                    var tenBangCap = await _context.Bangcaps
                        .Where(bc => bc.Id == idBangCap.Value)
                        .Select(bc => bc.TenBc)
                        .FirstOrDefaultAsync() ?? idBangCap.Value.ToString();
                    message += (trangThai.HasValue || idPhongBan.HasValue || idChucVu.HasValue ? " và " : "") + $"bằng cấp '{tenBangCap}'";
                }

                TempData["XuatExcelTB"] = message;
                return RedirectToAction("XemNV");
            }

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("DanhSachNhanVien");

                // Đặt tiêu đề cột
                string[] headers = new string[]
                {
            "STT", "Mã NV", "Họ tên", "Ngày sinh", "Nơi sinh", "Điện thoại", "Email",
            "Nguyên quán", "Hộ khẩu", "Thường trú", "Tạm trú", "CCCD", "Ngày cấp",
            "Nơi cấp", "Hình ảnh", "Lương cơ bản", "Trạng thái", "Giới tính",
            "Trình độ", "Dân tộc", "Phòng ban", "Chức vụ", "Bằng cấp",
            "Chuyên môn", "Quốc tịch", "Tôn giáo"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }

                // Điền dữ liệu
                int row = 2;
                int stt = 1;
                foreach (var nv in nhanViens)
                {
                    worksheet.Cells[row, 1].Value = stt++;
                    worksheet.Cells[row, 2].Value = nv.MaNv;
                    worksheet.Cells[row, 3].Value = nv.HoTen;
                    worksheet.Cells[row, 4].Value = nv.NgaySinh?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 5].Value = nv.NoiSinh;
                    worksheet.Cells[row, 6].Value = nv.DienThoaiNv;
                    worksheet.Cells[row, 7].Value = nv.Email;
                    worksheet.Cells[row, 8].Value = nv.NguyenQuan;
                    worksheet.Cells[row, 9].Value = nv.HoKhau;
                    worksheet.Cells[row, 10].Value = nv.ThuongTru;
                    worksheet.Cells[row, 11].Value = nv.TamTru;
                    worksheet.Cells[row, 12].Value = nv.Cccd;
                    worksheet.Cells[row, 13].Value = nv.NgayCap?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 14].Value = nv.NoiCap;
                    worksheet.Cells[row, 15].Value = nv.HinhAnh;
                    worksheet.Cells[row, 16].Value = nv.LuongCoBan;
                    worksheet.Cells[row, 17].Value = nv.IdtrangThaiNavigation?.TrangThai1;
                    worksheet.Cells[row, 18].Value = nv.IdgioiTinhNavigation?.GioiTinh1;
                    worksheet.Cells[row, 19].Value = nv.IdtrinhDoNavigation?.TenTd;
                    worksheet.Cells[row, 20].Value = nv.IddanTocNavigation?.TenDt;
                    worksheet.Cells[row, 21].Value = nv.IdphongBanNavigation?.TenPb;
                    worksheet.Cells[row, 22].Value = nv.IdchucVuNavigation?.TenCv;
                    worksheet.Cells[row, 23].Value = nv.IdbangCapNavigation?.TenBc;
                    worksheet.Cells[row, 24].Value = nv.IdchuyenMonNavigation?.TenCm;
                    worksheet.Cells[row, 25].Value = nv.IdquocTichNavigation?.TenQt;
                    worksheet.Cells[row, 26].Value = nv.IdtonGiaoNavigation?.TenTg;

                    row++;
                }

                // Định dạng tiêu đề
                using (var range = worksheet.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                // Tự động điều chỉnh độ rộng cột
                worksheet.Cells[1, 1, row - 1, headers.Length].AutoFitColumns();
                worksheet.Cells[2, 16, row - 1, 16].Style.Numberformat.Format = "#,##0";
                worksheet.Cells[2, 4, row - 1, 4].Style.Numberformat.Format = "dd/mm/yyyy";
                worksheet.Cells[2, 13, row - 1, 13].Style.Numberformat.Format = "dd/mm/yyyy";

                // Tạo tên file dựa trên các tiêu chí lọc, sử dụng tên trạng thái thay vì ID
                string fileName = "DanhSachNhanVien";
                if (trangThai.HasValue)
                {
                    var tenTrangThai = await _context.Trangthais
                        .Where(t => t.Id == trangThai.Value)
                        .Select(t => t.TrangThai1)
                        .FirstOrDefaultAsync() ?? trangThai.Value.ToString();
                    // Thay khoảng trắng bằng dấu gạch dưới để tên file hợp lệ
                    tenTrangThai = tenTrangThai.Replace(" ", "_");
                    fileName += $"_TrangThai_{tenTrangThai}";
                }
                if (idPhongBan.HasValue)
                {
                    var tenPhongBan = await _context.Phongbans
                        .Where(pb => pb.Id == idPhongBan.Value)
                        .Select(pb => pb.TenPb)
                        .FirstOrDefaultAsync() ?? idPhongBan.Value.ToString();
                    // Thay khoảng trắng bằng dấu gạch dưới để tên file hợp lệ
                    tenPhongBan = tenPhongBan.Replace(" ", "_");
                    fileName += $"_PhongBan_{tenPhongBan}";
                }
                if (idChucVu.HasValue)
                {
                    var tenChucVu = await _context.Chucvus
                        .Where(cv => cv.Id == idChucVu.Value)
                        .Select(cv => cv.TenCv)
                        .FirstOrDefaultAsync() ?? idChucVu.Value.ToString();
                    // Thay khoảng trắng bằng dấu gạch dưới để tên file hợp lệ
                    tenChucVu = tenChucVu.Replace(" ", "_");
                    fileName += $"_ChucVu_{tenChucVu}";
                }
                if (idBangCap.HasValue)
                {
                    var tenBangCap = await _context.Bangcaps
                        .Where(bc => bc.Id == idBangCap.Value)
                        .Select(bc => bc.TenBc)
                        .FirstOrDefaultAsync() ?? idBangCap.Value.ToString();
                    // Thay khoảng trắng bằng dấu gạch dưới để tên file hợp lệ
                    tenBangCap = tenBangCap.Replace(" ", "_");
                    fileName += $"_BangCap_{tenBangCap}";
                }
                fileName += $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                var stream = new MemoryStream(package.GetAsByteArray());
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
        [HttpGet]
        public async Task<IActionResult> ExportExcelNVTheoPB(int? idPhongBan)
        {
            //Lấy dữ liệu nhân viên, lọc theo phòng ban nếu có
            var nhanViens = await _context.Nhanviens
                .Include(n => n.IdtrangThaiNavigation)
                .Include(n => n.IdgioiTinhNavigation)
                .Include(n => n.IdtrinhDoNavigation)
                .Include(n => n.IddanTocNavigation)
                .Include(n => n.IdphongBanNavigation)
                .Include(n => n.IdchucVuNavigation)
                .Include(n => n.IdbangCapNavigation)
                .Include(n => n.IdchuyenMonNavigation)
                .Include(n => n.IdquocTichNavigation)
                .Include(n => n.IdtonGiaoNavigation)
                .Where(n => idPhongBan == null || n.IdphongBan == idPhongBan)
                .ToListAsync();
            // Kiểm tra nếu không có dữ liệu khi phòng ban được chỉ định
            if (idPhongBan.HasValue && !nhanViens.Any())
            {
                // Lấy tên phòng ban từ database (giả sử có bảng PhongBans)
                var tenPhongBan = await _context.Phongbans
                    .Where(pb => pb.Id == idPhongBan.Value)
                    .Select(pb => pb.TenPb)
                    .FirstOrDefaultAsync() ?? idPhongBan.Value.ToString(); // Fallback nếu không tìm thấy

                TempData["XuatExcelTB"] = $"Không có nhân viên nào thuộc phòng ban '{tenPhongBan}'";
                return RedirectToAction("XemNV"); // Thay đổi action name theo controller của bạn
            }
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("DanhSachNhanVien");

                // Đặt tiêu đề cột
                string[] headers = new string[]
                {
                "STT", "Mã NV", "Họ tên", "Ngày sinh", "Nơi sinh", "Điện thoại", "Email",
                "Nguyên quán", "Hộ khẩu", "Thường trú", "Tạm trú", "CCCD", "Ngày cấp",
                "Nơi cấp", "Hình ảnh", "Lương cơ bản", "Trạng thái", "Giới tính",
                "Trình độ", "Dân tộc", "Phòng ban", "Chức vụ", "Bằng cấp",
                "Chuyên môn", "Quốc tịch", "Tôn giáo"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }

                // Điền dữ liệu
                int row = 2;
                int stt = 1;
                foreach (var nv in nhanViens)
                {
                    worksheet.Cells[row, 1].Value = stt++;
                    worksheet.Cells[row, 2].Value = nv.MaNv;
                    worksheet.Cells[row, 3].Value = nv.HoTen;
                    worksheet.Cells[row, 4].Value = nv.NgaySinh?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 5].Value = nv.NoiSinh;
                    worksheet.Cells[row, 6].Value = nv.DienThoaiNv;
                    worksheet.Cells[row, 7].Value = nv.Email;
                    worksheet.Cells[row, 8].Value = nv.NguyenQuan;
                    worksheet.Cells[row, 9].Value = nv.HoKhau;
                    worksheet.Cells[row, 10].Value = nv.ThuongTru;
                    worksheet.Cells[row, 11].Value = nv.TamTru;
                    worksheet.Cells[row, 12].Value = nv.Cccd;
                    worksheet.Cells[row, 13].Value = nv.NgayCap?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 14].Value = nv.NoiCap;
                    worksheet.Cells[row, 15].Value = nv.HinhAnh;
                    worksheet.Cells[row, 16].Value = nv.LuongCoBan;
                    worksheet.Cells[row, 17].Value = nv.IdtrangThaiNavigation?.TrangThai1; // Tên trạng thái
                    worksheet.Cells[row, 18].Value = nv.IdgioiTinhNavigation?.GioiTinh1; // Tên giới tính
                    worksheet.Cells[row, 19].Value = nv.IdtrinhDoNavigation?.TenTd; // Tên trình độ
                    worksheet.Cells[row, 20].Value = nv.IddanTocNavigation?.TenDt; // Tên dân tộc
                    worksheet.Cells[row, 21].Value = nv.IdphongBanNavigation?.TenPb; // Tên phòng ban
                    worksheet.Cells[row, 22].Value = nv.IdchucVuNavigation?.TenCv; // Tên chức vụ
                    worksheet.Cells[row, 23].Value = nv.IdbangCapNavigation?.TenBc; // Tên bằng cấp
                    worksheet.Cells[row, 24].Value = nv.IdchuyenMonNavigation?.TenCm; // Tên chuyên môn
                    worksheet.Cells[row, 25].Value = nv.IdquocTichNavigation?.TenQt; // Tên quốc tịch
                    worksheet.Cells[row, 26].Value = nv.IdtonGiaoNavigation?.TenTg; // Tên tôn giáo

                    row++;
                }

                // Định dạng tiêu đề
                using (var range = worksheet.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                // Tự động điều chỉnh độ rộng cột
                worksheet.Cells[1, 1, row - 1, headers.Length].AutoFitColumns();

                // Định dạng số tiền VNĐ
                worksheet.Cells[2, 16, row - 1, 16].Style.Numberformat.Format = "#,##0";

                // Định dạng ngày tháng
                worksheet.Cells[2, 4, row - 1, 4].Style.Numberformat.Format = "dd/mm/yyyy";
                worksheet.Cells[2, 13, row - 1, 13].Style.Numberformat.Format = "dd/mm/yyyy";
                // Lấy tên phòng ban từ database (giả sử có bảng PhongBans)
                var tenPhongBan = await _context.Phongbans
                    .Where(pb => pb.Id == idPhongBan.Value)
                    .Select(pb => pb.TenPb)
                    .FirstOrDefaultAsync() ?? idPhongBan.Value.ToString(); // Fallback nếu không tìm thấy
                                                                           // Chuẩn bị file để tải về
                var stream = new MemoryStream(package.GetAsByteArray());
                string fileName = idPhongBan.HasValue
                    ? $"NhanVien_PhongBan_{tenPhongBan}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                    : $"DanhSachNhanVien_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
        [HttpGet]
        public async Task<IActionResult> ExportExcelNVTheoCV(int? idChucVu)
        {
            //Lấy dữ liệu nhân viên, lọc theo phòng ban nếu có
            var nhanViens = await _context.Nhanviens
                .Include(n => n.IdtrangThaiNavigation)
                .Include(n => n.IdgioiTinhNavigation)
                .Include(n => n.IdtrinhDoNavigation)
                .Include(n => n.IddanTocNavigation)
                .Include(n => n.IdphongBanNavigation)
                .Include(n => n.IdchucVuNavigation)
                .Include(n => n.IdbangCapNavigation)
                .Include(n => n.IdchuyenMonNavigation)
                .Include(n => n.IdquocTichNavigation)
                .Include(n => n.IdtonGiaoNavigation)
                .Where(n => idChucVu == null || n.IdchucVu == idChucVu)
                .ToListAsync();
            // Kiểm tra nếu không có dữ liệu khi chức vụ được chỉ định
            if (idChucVu.HasValue && !nhanViens.Any())
            {
                // Lấy tên chức vụ từ database (nếu có bảng ChucVu)
                var tenChucVu = await _context.Chucvus
                    .Where(cv => cv.Id == idChucVu.Value)
                    .Select(cv => cv.TenCv)
                    .FirstOrDefaultAsync() ?? idChucVu.Value.ToString(); // Fallback nếu không tìm thấy

                TempData["XuatExcelTB"] = $"Không có nhân viên nào thuộc chức vụ '{tenChucVu}'";
                return RedirectToAction("XemNV"); // Thay đổi action name theo controller của bạn
            }
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("DanhSachNhanVien");

                // Đặt tiêu đề cột
                string[] headers = new string[]
                {
                "STT", "Mã NV", "Họ tên", "Ngày sinh", "Nơi sinh", "Điện thoại", "Email",
                "Nguyên quán", "Hộ khẩu", "Thường trú", "Tạm trú", "CCCD", "Ngày cấp",
                "Nơi cấp", "Hình ảnh", "Lương cơ bản", "Trạng thái", "Giới tính",
                "Trình độ", "Dân tộc", "Phòng ban", "Chức vụ", "Bằng cấp",
                "Chuyên môn", "Quốc tịch", "Tôn giáo"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }

                // Điền dữ liệu
                int row = 2;
                int stt = 1;
                foreach (var nv in nhanViens)
                {
                    worksheet.Cells[row, 1].Value = stt++;
                    worksheet.Cells[row, 2].Value = nv.MaNv;
                    worksheet.Cells[row, 3].Value = nv.HoTen;
                    worksheet.Cells[row, 4].Value = nv.NgaySinh?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 5].Value = nv.NoiSinh;
                    worksheet.Cells[row, 6].Value = nv.DienThoaiNv;
                    worksheet.Cells[row, 7].Value = nv.Email;
                    worksheet.Cells[row, 8].Value = nv.NguyenQuan;
                    worksheet.Cells[row, 9].Value = nv.HoKhau;
                    worksheet.Cells[row, 10].Value = nv.ThuongTru;
                    worksheet.Cells[row, 11].Value = nv.TamTru;
                    worksheet.Cells[row, 12].Value = nv.Cccd;
                    worksheet.Cells[row, 13].Value = nv.NgayCap?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 14].Value = nv.NoiCap;
                    worksheet.Cells[row, 15].Value = nv.HinhAnh;
                    worksheet.Cells[row, 16].Value = nv.LuongCoBan;
                    worksheet.Cells[row, 17].Value = nv.IdtrangThaiNavigation?.TrangThai1; // Tên trạng thái
                    worksheet.Cells[row, 18].Value = nv.IdgioiTinhNavigation?.GioiTinh1; // Tên giới tính
                    worksheet.Cells[row, 19].Value = nv.IdtrinhDoNavigation?.TenTd; // Tên trình độ
                    worksheet.Cells[row, 20].Value = nv.IddanTocNavigation?.TenDt; // Tên dân tộc
                    worksheet.Cells[row, 21].Value = nv.IdphongBanNavigation?.TenPb; // Tên phòng ban
                    worksheet.Cells[row, 22].Value = nv.IdchucVuNavigation?.TenCv; // Tên chức vụ
                    worksheet.Cells[row, 23].Value = nv.IdbangCapNavigation?.TenBc; // Tên bằng cấp
                    worksheet.Cells[row, 24].Value = nv.IdchuyenMonNavigation?.TenCm; // Tên chuyên môn
                    worksheet.Cells[row, 25].Value = nv.IdquocTichNavigation?.TenQt; // Tên quốc tịch
                    worksheet.Cells[row, 26].Value = nv.IdtonGiaoNavigation?.TenTg; // Tên tôn giáo

                    row++;
                }

                // Định dạng tiêu đề
                using (var range = worksheet.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                // Tự động điều chỉnh độ rộng cột
                worksheet.Cells[1, 1, row - 1, headers.Length].AutoFitColumns();

                // Định dạng số tiền VNĐ
                worksheet.Cells[2, 16, row - 1, 16].Style.Numberformat.Format = "#,##0";

                // Định dạng ngày tháng
                worksheet.Cells[2, 4, row - 1, 4].Style.Numberformat.Format = "dd/mm/yyyy";
                worksheet.Cells[2, 13, row - 1, 13].Style.Numberformat.Format = "dd/mm/yyyy";
                // Lấy tên chức vụ từ database (nếu có bảng ChucVu)
                var tenChucVu = await _context.Chucvus
                    .Where(cv => cv.Id == idChucVu.Value)
                    .Select(cv => cv.TenCv)
                    .FirstOrDefaultAsync() ?? idChucVu.Value.ToString(); // Fallback nếu không tìm thấy
                                                                         // Chuẩn bị file để tải về
                var stream = new MemoryStream(package.GetAsByteArray());
                string fileName = idChucVu.HasValue
                    ? $"NhanVien_ChucVu_{tenChucVu}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                    : $"DanhSachNhanVien_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
        [HttpGet]
        public async Task<IActionResult> ExportExcelNVTheoBC(int? idBangCap)
        {
            //Lấy dữ liệu nhân viên, lọc theo phòng ban nếu có
            var nhanViens = await _context.Nhanviens
                .Include(n => n.IdtrangThaiNavigation)
                .Include(n => n.IdgioiTinhNavigation)
                .Include(n => n.IdtrinhDoNavigation)
                .Include(n => n.IddanTocNavigation)
                .Include(n => n.IdphongBanNavigation)
                .Include(n => n.IdchucVuNavigation)
                .Include(n => n.IdbangCapNavigation)
                .Include(n => n.IdchuyenMonNavigation)
                .Include(n => n.IdquocTichNavigation)
                .Include(n => n.IdtonGiaoNavigation)
                .Where(n => idBangCap == null || n.IdbangCap == idBangCap)
                .ToListAsync();
            // Kiểm tra nếu không có dữ liệu khi bằng cấp được chỉ định
            if (idBangCap.HasValue && !nhanViens.Any())
            {
                // Lấy tên bằng cấp từ database (giả sử có bảng BangCaps)
                var tenBangCap = await _context.Bangcaps
                    .Where(bc => bc.Id == idBangCap.Value)
                    .Select(bc => bc.TenBc)
                    .FirstOrDefaultAsync() ?? idBangCap.Value.ToString(); // Fallback nếu không tìm thấy

                TempData["XuatExcelTB"] = $"Không có nhân viên nào thuộc bằng cấp '{tenBangCap}'";
                return RedirectToAction("XemNV"); // Thay đổi action name theo controller của bạn
            }
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("DanhSachNhanVien");

                // Đặt tiêu đề cột
                string[] headers = new string[]
                {
                "STT", "Mã NV", "Họ tên", "Ngày sinh", "Nơi sinh", "Điện thoại", "Email",
                "Nguyên quán", "Hộ khẩu", "Thường trú", "Tạm trú", "CCCD", "Ngày cấp",
                "Nơi cấp", "Hình ảnh", "Lương cơ bản", "Trạng thái", "Giới tính",
                "Trình độ", "Dân tộc", "Phòng ban", "Chức vụ", "Bằng cấp",
                "Chuyên môn", "Quốc tịch", "Tôn giáo"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }

                // Điền dữ liệu
                int row = 2;
                int stt = 1;
                foreach (var nv in nhanViens)
                {
                    worksheet.Cells[row, 1].Value = stt++;
                    worksheet.Cells[row, 2].Value = nv.MaNv;
                    worksheet.Cells[row, 3].Value = nv.HoTen;
                    worksheet.Cells[row, 4].Value = nv.NgaySinh?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 5].Value = nv.NoiSinh;
                    worksheet.Cells[row, 6].Value = nv.DienThoaiNv;
                    worksheet.Cells[row, 7].Value = nv.Email;
                    worksheet.Cells[row, 8].Value = nv.NguyenQuan;
                    worksheet.Cells[row, 9].Value = nv.HoKhau;
                    worksheet.Cells[row, 10].Value = nv.ThuongTru;
                    worksheet.Cells[row, 11].Value = nv.TamTru;
                    worksheet.Cells[row, 12].Value = nv.Cccd;
                    worksheet.Cells[row, 13].Value = nv.NgayCap?.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 14].Value = nv.NoiCap;
                    worksheet.Cells[row, 15].Value = nv.HinhAnh;
                    worksheet.Cells[row, 16].Value = nv.LuongCoBan;
                    worksheet.Cells[row, 17].Value = nv.IdtrangThaiNavigation?.TrangThai1; // Tên trạng thái
                    worksheet.Cells[row, 18].Value = nv.IdgioiTinhNavigation?.GioiTinh1; // Tên giới tính
                    worksheet.Cells[row, 19].Value = nv.IdtrinhDoNavigation?.TenTd; // Tên trình độ
                    worksheet.Cells[row, 20].Value = nv.IddanTocNavigation?.TenDt; // Tên dân tộc
                    worksheet.Cells[row, 21].Value = nv.IdphongBanNavigation?.TenPb; // Tên phòng ban
                    worksheet.Cells[row, 22].Value = nv.IdchucVuNavigation?.TenCv; // Tên chức vụ
                    worksheet.Cells[row, 23].Value = nv.IdbangCapNavigation?.TenBc; // Tên bằng cấp
                    worksheet.Cells[row, 24].Value = nv.IdchuyenMonNavigation?.TenCm; // Tên chuyên môn
                    worksheet.Cells[row, 25].Value = nv.IdquocTichNavigation?.TenQt; // Tên quốc tịch
                    worksheet.Cells[row, 26].Value = nv.IdtonGiaoNavigation?.TenTg; // Tên tôn giáo

                    row++;
                }

                // Định dạng tiêu đề
                using (var range = worksheet.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                // Tự động điều chỉnh độ rộng cột
                worksheet.Cells[1, 1, row - 1, headers.Length].AutoFitColumns();

                // Định dạng số tiền VNĐ
                worksheet.Cells[2, 16, row - 1, 16].Style.Numberformat.Format = "#,##0";

                // Định dạng ngày tháng
                worksheet.Cells[2, 4, row - 1, 4].Style.Numberformat.Format = "dd/mm/yyyy";
                worksheet.Cells[2, 13, row - 1, 13].Style.Numberformat.Format = "dd/mm/yyyy";
                // Lấy tên bằng cấp từ database (giả sử có bảng BangCaps)
                var tenBangCap = await _context.Bangcaps
                    .Where(bc => bc.Id == idBangCap.Value)
                    .Select(bc => bc.TenBc)
                    .FirstOrDefaultAsync() ?? idBangCap.Value.ToString(); // Fallback nếu không tìm thấy
                                                                          // Chuẩn bị file để tải về
                var stream = new MemoryStream(package.GetAsByteArray());
                string fileName = idBangCap.HasValue
                    ? $"NhanVien_BangCap_{tenBangCap}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                    : $"DanhSachNhanVien_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }








        // GET: Nguoidungs
        public async Task<IActionResult> XemHDLD(int page = 1, int pageSize = 10)
        {
            // Lấy ngày hiện tại
            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            var twoMonthsFromNow = currentDate.AddMonths(2);

            // Lấy tất cả hợp đồng để cập nhật trạng thái
            var allHopDongs = await _context.Hopdonglaodongs.ToListAsync();

            // Cập nhật trạng thái cho từng hợp đồng
            foreach (var item in allHopDongs)
            {
                if (item.NgayKetThuc.HasValue)
                {
                    if (item.NgayKetThuc <= currentDate)
                    {
                        item.TrangThai = 0; // Đã hết hạn
                    }
                    else if (item.NgayKetThuc <= twoMonthsFromNow)
                    {
                        item.TrangThai = 2; // Sắp đáo hạn
                    }
                    else
                    {
                        item.TrangThai = 1; // Đang hiệu lực
                    }
                }
            }

            // Lưu thay đổi vào cơ sở dữ liệu
            await _context.SaveChangesAsync();

            // Lấy dữ liệu phân trang sau khi cập nhật
            var applicationDbContext = _context.Hopdonglaodongs
                .Include(n => n.IdnhanVienNavigation)
                .Skip((page - 1) * pageSize)  // Bỏ qua các trang trước
                .Take(pageSize);              // Lấy số bản ghi cho trang hiện tại

            // Tính tổng số bản ghi
            var totalItems = await _context.Hopdonglaodongs.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;

            // Gọi hàm GetData (nếu cần)
            GetData();

            // Trả về view với dữ liệu đã phân trang
            return View(await applicationDbContext.ToListAsync());
        }
        public async Task<IActionResult> TimKiemHDLD(string TuKhoa = "", DateOnly? NgayBD = null, DateOnly? NgayKT = null, int page = 1, int pageSize = 10)
        {
            List<Hopdonglaodong> hopdonglaodongs;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Lấy ngày hiện tại
            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            var twoMonthsFromNow = currentDate.AddMonths(2);

            // Cập nhật trạng thái cho tất cả hợp đồng trước khi lọc
            var allHopDongs = await _context.Hopdonglaodongs.ToListAsync();
            foreach (var item in allHopDongs)
            {
                if (item.NgayKetThuc.HasValue)
                {
                    if (item.NgayKetThuc <= currentDate)
                    {
                        item.TrangThai = 0; // Đã hết hạn
                    }
                    else if (item.NgayKetThuc <= twoMonthsFromNow)
                    {
                        item.TrangThai = 2; // Sắp đáo hạn
                    }
                    else
                    {
                        item.TrangThai = 1; // Đang hiệu lực
                    }
                }
            }
            await _context.SaveChangesAsync();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Hopdonglaodongs
                .Include(n => n.IdnhanVienNavigation)
                .AsQueryable();

            // Lọc theo từ khóa nếu có
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(p => p.MaHd.Contains(TuKhoa) ||
                                        p.LuongCb.ToString() == TuKhoa ||
                                        p.IdnhanVienNavigation.HoTen.Contains(TuKhoa));
                ViewBag.sotukhoa = await query.CountAsync();
            }

            // Lọc theo ngày bắt đầu nếu có
            if (NgayBD.HasValue)
            {
                query = query.Where(p => p.NgayVaoLam == NgayBD.Value);
                ViewBag.sotukhoangaybd = await query.CountAsync();
            }

            // Lọc theo ngày kết thúc nếu có
            if (NgayKT.HasValue)
            {
                query = query.Where(p => p.NgayKetThuc == NgayKT.Value);
                ViewBag.sotukhoangaykt = await query.CountAsync();
            }

            // Tính tổng số bản ghi sau khi lọc
            totalItems = await query.CountAsync();

            // Lấy dữ liệu phân trang
            hopdonglaodongs = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            ViewBag.sotukhoa = totalItems;

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;
            ViewBag.NgayBD = NgayBD;
            ViewBag.NgayKT = NgayKT;

            // Gọi hàm GetData (nếu cần)
            GetData();

            // Trả về view
            return View(hopdonglaodongs);
        }
        public async Task<IActionResult> LocHDLDTheoTT(int trangThaiFilter = -1, int page = 1, int pageSize = 10)
        {
            // Truy vấn cơ bản với Include để tải navigation properties
            var query = _context.Hopdonglaodongs
                .Include(n => n.IdnhanVienNavigation)
                .AsQueryable();

            ViewBag.tongsonghiphep = _context.Hopdonglaodongs
                .Include(n => n.IdnhanVienNavigation)
                .Count();

            // Lọc theo trạng thái nếu trangThaiFilter hợp lệ (khác -1)
            if (trangThaiFilter != -1)
            {
                query = query.Where(n => n.TrangThai == trangThaiFilter);
            }

            // Tính tổng số bản ghi sau khi lọc
            int totalItems = await query.CountAsync();

            // Áp dụng phân trang
            var hopdonglaodongs = await query
                .Skip((page - 1) * pageSize) // Bỏ qua các bản ghi của trang trước
                .Take(pageSize)              // Lấy số bản ghi theo pageSize
                .ToListAsync();

            // Tính tổng số trang
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.TrangThaiFilter = trangThaiFilter;

            GetData();
            return View(hopdonglaodongs);
        }
        // GET: Nguoidungs/Details/5
        public async Task<IActionResult> ChiTietHDLD(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Lấy hợp đồng lao động theo id
            var hopdonglaodong = await _context.Hopdonglaodongs
                .Include(n => n.IdnhanVienNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (hopdonglaodong == null)
            {
                return NotFound();
            }

            // Lấy ngày hiện tại
            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            var twoMonthsFromNow = currentDate.AddMonths(2);

            // Cập nhật trạng thái cho hợp đồng
            if (hopdonglaodong.NgayKetThuc.HasValue)
            {
                if (hopdonglaodong.NgayKetThuc <= currentDate)
                {
                    hopdonglaodong.TrangThai = 0; // Đã hết hạn
                }
                else if (hopdonglaodong.NgayKetThuc <= twoMonthsFromNow)
                {
                    hopdonglaodong.TrangThai = 2; // Sắp đáo hạn
                }
                else
                {
                    hopdonglaodong.TrangThai = 1; // Đang hiệu lực
                }

                // Lưu thay đổi vào cơ sở dữ liệu
                await _context.SaveChangesAsync();
            }

            // Gọi hàm GetData (nếu cần)
            GetData();

            // Trả về view với dữ liệu đã cập nhật
            return View(hopdonglaodong);
        }
        // GET: Nguoidungs/Create
        public IActionResult ThemHDLD()
        {
            ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen");

            GetData();
            return View();
        }

        // POST: Nguoidungs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemHDLD([Bind("Id,MaHd,NgayVaoLam,NgayKetThuc,LuongCb,NgayTao,TrangThai,IdnhanVien")] Hopdonglaodong hopdonglaodong)
        {
            // Kiểm tra mã hợp đồng đã tồn tại chưa
            if (_context.Hopdonglaodongs.Any(hd => hd.MaHd == hopdonglaodong.MaHd))
            {
                TempData["ThemHDLDThatBai"] = "Mã hợp đồng đã tồn tại!";
                ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", hopdonglaodong.IdnhanVien);
                GetData();
                return View(hopdonglaodong);
            }
            // Lấy ngày hiện tại
            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            var sau36thang = hopdonglaodong.NgayVaoLam.Value.AddMonths(36);
            if (hopdonglaodong.NgayKetThuc > sau36thang)
            {
                TempData["ThemHDLDThatBai"] = "Thời gian làm việc không quá 36 tháng!";
                ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", hopdonglaodong.IdnhanVien);
                GetData();
                return View(hopdonglaodong);
            }
            if (hopdonglaodong.NgayKetThuc < hopdonglaodong.NgayVaoLam)
            {
                TempData["ThemHDLDThatBai"] = "Ngày vào làm phải sớm hơn ngày kết thúc!";
                ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", hopdonglaodong.IdnhanVien);
                GetData();
                return View(hopdonglaodong);
            }
            //if (ModelState.IsValid)
            //{
            //    _context.Add(nguoidung);
            //    await _context.SaveChangesAsync();
            //    return RedirectToAction(nameof(Index));
            //}
            _context.Add(hopdonglaodong);
            await _context.SaveChangesAsync();
            TempData["ThemHDLDThanhCong"] = "Thêm hợp đồng lao động thành công!";
            return RedirectToAction(nameof(XemHDLD));
        }

        // GET: Hopdonglaodongs/Edit/5
        public IActionResult SuaHDLD(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hopdonglaodong = _context.Hopdonglaodongs.Find(id);
            if (hopdonglaodong == null)
            {
                return NotFound();
            }

            ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", hopdonglaodong.IdnhanVien);
            GetData(); // Giả sử GetData() là phương thức bạn đã định nghĩa để lấy dữ liệu bổ sung
            return View(hopdonglaodong);
        }

        // POST: Hopdonglaodongs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaHDLD(int id, [Bind("Id,MaHd,NgayVaoLam,NgayKetThuc,LuongCb,NgayTao,TrangThai,IdnhanVien")] Hopdonglaodong hopdonglaodong)
        {
            if (id != hopdonglaodong.Id)
            {
                return NotFound();
            }

            // Kiểm tra điều kiện ngày kết thúc không vượt quá 36 tháng từ ngày vào làm
            var sau36thang = hopdonglaodong.NgayVaoLam.Value.AddMonths(36);
            if (hopdonglaodong.NgayKetThuc > sau36thang)
            {
                ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", hopdonglaodong.IdnhanVien);
                GetData();

                TempData["SuaHDLDThatBai"] = "Thời gian làm việc không quá 36 tháng!";
                return View(hopdonglaodong);
            }

            if (hopdonglaodong.NgayKetThuc < hopdonglaodong.NgayVaoLam)
            {
                TempData["SuaHDLDThatBai"] = "Ngày vào làm phải sớm hơn ngày kết thúc!";
                ViewData["IdnhanVien"] = new SelectList(_context.Nhanviens, "Id", "HoTen", hopdonglaodong.IdnhanVien);
                GetData();
                return View(hopdonglaodong);
            }
            try
            {
                _context.Update(hopdonglaodong);
                await _context.SaveChangesAsync();
                TempData["SuaHDLDThanhCong"] = "Sửa hợp đồng lao động thành công!";
                return RedirectToAction(nameof(XemHDLD));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Hopdonglaodongs.Any(e => e.Id == hopdonglaodong.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }
        // GET: Nguoidungs
        public async Task<IActionResult> XemHDLDCaNhan(int page = 1, int pageSize = 10)
        {
            // Lấy ngày hiện tại
            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            var twoMonthsFromNow = currentDate.AddMonths(2);
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();
            // Lấy tất cả hợp đồng để cập nhật trạng thái
            var allHopDongs = await _context.Hopdonglaodongs
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .ToListAsync();

            // Cập nhật trạng thái cho từng hợp đồng
            foreach (var item in allHopDongs)
            {
                if (item.NgayKetThuc.HasValue)
                {
                    if (item.NgayKetThuc <= currentDate)
                    {
                        item.TrangThai = 0; // Đã hết hạn
                    }
                    else if (item.NgayKetThuc <= twoMonthsFromNow)
                    {
                        item.TrangThai = 2; // Sắp đáo hạn
                    }
                    else
                    {
                        item.TrangThai = 1; // Đang hiệu lực
                    }
                }
            }

            // Lưu thay đổi vào cơ sở dữ liệu
            await _context.SaveChangesAsync();

            // Lấy dữ liệu phân trang sau khi cập nhật
            var applicationDbContext = _context.Hopdonglaodongs
                .Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .Skip((page - 1) * pageSize)  // Bỏ qua các trang trước
                .Take(pageSize);              // Lấy số bản ghi cho trang hiện tại

            // Tính tổng số bản ghi
            var totalItems = await _context.Hopdonglaodongs.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán các giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;

            // Gọi hàm GetData (nếu cần)
            GetData();

            // Trả về view với dữ liệu đã phân trang
            return View(await applicationDbContext.ToListAsync());
        }
        public async Task<IActionResult> TimKiemHDLDCaNhan(string TuKhoa = "", DateOnly? NgayBD = null, DateOnly? NgayKT = null, int page = 1, int pageSize = 10)
        {
            List<Hopdonglaodong> hopdonglaodongs;
            int totalItems;
            int totalPages;

            // Chuẩn hóa TuKhoa
            TuKhoa = TuKhoa?.Trim();

            // Lấy ngày hiện tại
            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            var twoMonthsFromNow = currentDate.AddMonths(2);
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();
            // Cập nhật trạng thái cho tất cả hợp đồng trước khi lọc
            var allHopDongs = await _context.Hopdonglaodongs
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .ToListAsync();
            foreach (var item in allHopDongs)
            {
                if (item.NgayKetThuc.HasValue)
                {
                    if (item.NgayKetThuc <= currentDate)
                    {
                        item.TrangThai = 0; // Đã hết hạn
                    }
                    else if (item.NgayKetThuc <= twoMonthsFromNow)
                    {
                        item.TrangThai = 2; // Sắp đáo hạn
                    }
                    else
                    {
                        item.TrangThai = 1; // Đang hiệu lực
                    }
                }
            }
            await _context.SaveChangesAsync();

            // Truy vấn cơ bản với Include để luôn tải navigation properties
            var query = _context.Hopdonglaodongs
                .Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .AsQueryable();

            // Lọc theo từ khóa nếu có
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(p => p.MaHd.Contains(TuKhoa) ||
                                        p.LuongCb.ToString() == TuKhoa ||
                                        p.IdnhanVienNavigation.HoTen.Contains(TuKhoa));
                ViewBag.sotukhoa = await query.CountAsync();
            }

            // Lọc theo ngày bắt đầu nếu có
            if (NgayBD.HasValue)
            {
                query = query.Where(p => p.NgayVaoLam == NgayBD.Value);
                ViewBag.sotukhoangaybd = await query.CountAsync();
            }

            // Lọc theo ngày kết thúc nếu có
            if (NgayKT.HasValue)
            {
                query = query.Where(p => p.NgayKetThuc == NgayKT.Value);
                ViewBag.sotukhoangaykt = await query.CountAsync();
            }

            // Tính tổng số bản ghi sau khi lọc
            totalItems = await query.CountAsync();

            // Lấy dữ liệu phân trang
            hopdonglaodongs = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            ViewBag.sotukhoa = totalItems;

            // Tính tổng số trang
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.tukhoa = TuKhoa;
            ViewBag.NgayBD = NgayBD;
            ViewBag.NgayKT = NgayKT;

            // Gọi hàm GetData (nếu cần)
            GetData();

            // Trả về view
            return View(hopdonglaodongs);
        }
        public async Task<IActionResult> LocHDLDTheoTTCaNhan(int trangThaiFilter = -1, int page = 1, int pageSize = 10)
        {
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();
            // Truy vấn cơ bản với Include để tải navigation properties
            var query = _context.Hopdonglaodongs
                .Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .AsQueryable();

            ViewBag.tongsonghiphep = _context.Hopdonglaodongs
                .Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .Count();

            // Lọc theo trạng thái nếu trangThaiFilter hợp lệ (khác -1)
            if (trangThaiFilter != -1)
            {
                query = query.Where(n => n.TrangThai == trangThaiFilter);
            }

            // Tính tổng số bản ghi sau khi lọc
            int totalItems = await query.CountAsync();

            // Áp dụng phân trang
            var hopdonglaodongs = await query
                .Skip((page - 1) * pageSize) // Bỏ qua các bản ghi của trang trước
                .Take(pageSize)              // Lấy số bản ghi theo pageSize
                .ToListAsync();

            // Tính tổng số trang
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Gán giá trị cho ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPage = totalPages;
            ViewBag.TrangThaiFilter = trangThaiFilter;

            GetData();
            return View(hopdonglaodongs);
        }
        // GET: Nguoidungs/Details/5
        public async Task<IActionResult> ChiTietHDLDCaNhan(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var ndhientai = HttpContext.Session.GetString("nguoidung"); // Lấy tên đăng nhập từ Session
            var idnv = _context.Nguoidungs
                    .Where(n => n.TenDn == ndhientai) // Giả sử có cột TenDangNhap
                    .Select(n => n.IdnhanVienNavigation.Id)
                    .FirstOrDefault();
            // Lấy hợp đồng lao động theo id
            var hopdonglaodong = await _context.Hopdonglaodongs
                .Include(n => n.IdnhanVienNavigation)
                .Where(n => n.IdnhanVienNavigation.Id == idnv)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (hopdonglaodong == null)
            {
                return NotFound();
            }

            // Lấy ngày hiện tại
            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            var twoMonthsFromNow = currentDate.AddMonths(2);

            // Cập nhật trạng thái cho hợp đồng
            if (hopdonglaodong.NgayKetThuc.HasValue)
            {
                if (hopdonglaodong.NgayKetThuc <= currentDate)
                {
                    hopdonglaodong.TrangThai = 0; // Đã hết hạn
                }
                else if (hopdonglaodong.NgayKetThuc <= twoMonthsFromNow)
                {
                    hopdonglaodong.TrangThai = 2; // Sắp đáo hạn
                }
                else
                {
                    hopdonglaodong.TrangThai = 1; // Đang hiệu lực
                }

                // Lưu thay đổi vào cơ sở dữ liệu
                await _context.SaveChangesAsync();
            }

            // Gọi hàm GetData (nếu cần)
            GetData();

            // Trả về view với dữ liệu đã cập nhật
            return View(hopdonglaodong);
        }
        public async Task<IActionResult> ExportToWord(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Lấy hợp đồng lao động theo id
            var hopdonglaodong = await _context.Hopdonglaodongs
                .Include(n => n.IdnhanVienNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (hopdonglaodong == null)
            {
                return NotFound();
            }

            // Lấy ngày hiện tại và cập nhật trạng thái hợp đồng
            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            var twoMonthsFromNow = currentDate.AddMonths(2);

            if (hopdonglaodong.NgayKetThuc.HasValue)
            {
                if (hopdonglaodong.NgayKetThuc <= currentDate)
                {
                    hopdonglaodong.TrangThai = 0; // Đã hết hạn
                }
                else if (hopdonglaodong.NgayKetThuc <= twoMonthsFromNow)
                {
                    hopdonglaodong.TrangThai = 2; // Sắp đáo hạn
                }
                else
                {
                    hopdonglaodong.TrangThai = 1; // Đang hiệu lực
                }

                await _context.SaveChangesAsync();
            }

            try
            {
                // Tạo tài liệu Word bằng Open XML SDK
                using (var stream = new MemoryStream())
                {
                    // Tạo tài liệu Word
                    using (var wordDocument = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
                    {
                        // Thêm phần chính của tài liệu
                        MainDocumentPart mainPart = wordDocument.AddMainDocumentPart();

                        // Thiết lập ngôn ngữ mặc định cho tài liệu
                        var settingsPart = mainPart.AddNewPart<DocumentSettingsPart>();
                        settingsPart.Settings = new Settings(
                            new ThemeFontLanguages { Val = "vi-VN" },
                            new Languages { Val = "vi-VN" }
                        );

                        mainPart.Document = new Document();
                        Body body = mainPart.Document.AppendChild(new Body());

                        // Thiết lập lề trang (A4, lề trên 20mm, dưới 20mm, trái 30mm, phải 15mm)
                        SectionProperties sectionProps = new SectionProperties();
                        PageMargin pageMargin = new PageMargin
                        {
                            Top = 567,    // 20mm = 567 twips (1mm = 28.35 twips)
                            Bottom = 567, // 20mm
                            Left = 850,   // 30mm
                            Right = 425   // 15mm
                        };
                        sectionProps.Append(pageMargin);
                        body.Append(sectionProps);

                        // Định dạng font và cỡ chữ mặc định
                        RunProperties defaultRunProperties = new RunProperties();
                        defaultRunProperties.AppendChild(new RunFonts()
                        {
                            Ascii = "Times New Roman",
                            HighAnsi = "Times New Roman",
                            EastAsia = "Times New Roman" // Hỗ trợ tiếng Việt
                        });
                        defaultRunProperties.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "26" }); // Cỡ chữ 13 (26 half-point)
                        defaultRunProperties.AppendChild(new Languages() { Val = "vi-VN" }); // Thiết lập ngôn ngữ tiếng Việt

                        // Quốc hiệu: CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM
                        Paragraph quocHieuPara = body.AppendChild(new Paragraph());
                        quocHieuPara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }));
                        Run quocHieuRun = quocHieuPara.AppendChild(new Run());
                        quocHieuRun.AppendChild(new RunProperties(new Bold(), new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman", HighAnsi = "Times New Roman", EastAsia = "Times New Roman" }, new Languages() { Val = "vi-VN" }));
                        quocHieuRun.AppendChild(new Text("CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM"));

                        // Tiêu ngữ: Độc lập - Tự do - Hạnh phúc
                        Paragraph tieuNguPara = body.AppendChild(new Paragraph());
                        tieuNguPara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }));
                        Run tieuNguRun = tieuNguPara.AppendChild(new Run());
                        tieuNguRun.AppendChild(new RunProperties(new Bold(), new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman", HighAnsi = "Times New Roman", EastAsia = "Times New Roman" }, new Languages() { Val = "vi-VN" }));
                        tieuNguRun.AppendChild(new Text("Độc lập - Tự do - Hạnh phúc"));

                        // Dòng kẻ ngang dưới tiêu ngữ
                        Paragraph linePara = body.AppendChild(new Paragraph());
                        linePara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }));
                        Run lineRun = linePara.AppendChild(new Run());
                        lineRun.AppendChild(new RunProperties(new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman", HighAnsi = "Times New Roman", EastAsia = "Times New Roman" }, new Languages() { Val = "vi-VN" }));
                        lineRun.AppendChild(new Text("-----------------"));

                        // Tên công ty (giả định)
                        Paragraph companyNamePara = body.AppendChild(new Paragraph());
                        companyNamePara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Left }));
                        Run companyNameRun = companyNamePara.AppendChild(new Run());
                        companyNameRun.AppendChild(new RunProperties(new Bold(), new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman", HighAnsi = "Times New Roman", EastAsia = "Times New Roman" }, new Languages() { Val = "vi-VN" }));
                        companyNameRun.AppendChild(new Text("CÔNG TY TNHH XYZ"));

                        // Số hợp đồng
                        Paragraph soHopDongPara = body.AppendChild(new Paragraph());
                        soHopDongPara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Left }));
                        Run soHopDongRun = soHopDongPara.AppendChild(new Run());
                        soHopDongRun.AppendChild(new RunProperties(new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman", HighAnsi = "Times New Roman", EastAsia = "Times New Roman" }, new Languages() { Val = "vi-VN" }));
                        soHopDongRun.AppendChild(new Text($"Số: {hopdonglaodong.Id}/HĐLĐ"));

                        // Địa danh và ngày tháng
                        Paragraph diaDanhPara = body.AppendChild(new Paragraph());
                        diaDanhPara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Right }));
                        Run diaDanhRun = diaDanhPara.AppendChild(new Run());
                        diaDanhRun.AppendChild(new RunProperties(new Italic(), new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman", HighAnsi = "Times New Roman", EastAsia = "Times New Roman" }, new Languages() { Val = "vi-VN" }));
                        diaDanhRun.AppendChild(new Text($"An Giang, ngày {currentDate.Day} tháng {currentDate.Month} năm {currentDate.Year}"));

                        // Khoảng cách
                        body.AppendChild(new Paragraph());

                        // Tiêu đề: HỢP ĐỒNG LAO ĐỘNG
                        Paragraph titlePara = body.AppendChild(new Paragraph());
                        titlePara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }, new SpacingBetweenLines() { Before = "120", After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }));
                        Run titleRun = titlePara.AppendChild(new Run());
                        titleRun.AppendChild(new RunProperties(new Bold(), new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "28" }, new RunFonts() { Ascii = "Times New Roman", HighAnsi = "Times New Roman", EastAsia = "Times New Roman" }, new Languages() { Val = "vi-VN" }));
                        titleRun.AppendChild(new Text("HỢP ĐỒNG LAO ĐỘNG"));

                        // Khoảng cách
                        body.AppendChild(new Paragraph());

                        // Tiêu đề: THÔNG TIN NHÂN VIÊN
                        Paragraph employeeTitlePara = body.AppendChild(new Paragraph());
                        employeeTitlePara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Left }, new SpacingBetweenLines() { Before = "120", After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }));
                        Run employeeTitleRun = employeeTitlePara.AppendChild(new Run());
                        employeeTitleRun.AppendChild(new RunProperties(new Bold(), new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "26" }, new RunFonts() { Ascii = "Times New Roman", HighAnsi = "Times New Roman", EastAsia = "Times New Roman" }, new Languages() { Val = "vi-VN" }));
                        employeeTitleRun.AppendChild(new Text("THÔNG TIN NHÂN VIÊN"));

                        // Họ và tên
                        Paragraph namePara = body.AppendChild(new Paragraph());
                        namePara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Left }, new SpacingBetweenLines() { Before = "120", After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }));
                        Run nameRun = namePara.AppendChild(new Run());
                        nameRun.AppendChild(defaultRunProperties.CloneNode(true));
                        // Chuẩn hóa dữ liệu đầu vào thành Unicode (UTF-8)
                        string hoTen = hopdonglaodong.IdnhanVienNavigation?.HoTen ?? "Không có thông tin";

                        nameRun.AppendChild(new Text($"Họ và tên: {hoTen}"));

                        // Mã nhân viên
                        Paragraph maNvPara = body.AppendChild(new Paragraph());
                        maNvPara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Left }, new SpacingBetweenLines() { Before = "120", After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }));
                        Run maNvRun = maNvPara.AppendChild(new Run());
                        maNvRun.AppendChild(defaultRunProperties.CloneNode(true));
                        // Chuẩn hóa dữ liệu đầu vào thành Unicode (UTF-8)
                        string maNv = hopdonglaodong.IdnhanVienNavigation?.MaNv ?? "Không có thông tin";

                        maNvRun.AppendChild(new Text($"Mã nhân viên: {maNv}"));

                        // Khoảng cách
                        body.AppendChild(new Paragraph());

                        // Tiêu đề: THÔNG TIN HỢP ĐỒNG
                        Paragraph contractTitlePara = body.AppendChild(new Paragraph());
                        contractTitlePara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Left }, new SpacingBetweenLines() { Before = "120", After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }));
                        Run contractTitleRun = contractTitlePara.AppendChild(new Run());
                        contractTitleRun.AppendChild(new RunProperties(new Bold(), new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "26" }, new RunFonts() { Ascii = "Times New Roman", HighAnsi = "Times New Roman", EastAsia = "Times New Roman" }, new Languages() { Val = "vi-VN" }));
                        contractTitleRun.AppendChild(new Text("THÔNG TIN HỢP ĐỒNG"));

                        // Ngày bắt đầu
                        Paragraph startDatePara = body.AppendChild(new Paragraph());
                        startDatePara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Left }, new SpacingBetweenLines() { Before = "120", After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }));
                        Run startDateRun = startDatePara.AppendChild(new Run());
                        startDateRun.AppendChild(defaultRunProperties.CloneNode(true));
                        startDateRun.AppendChild(new Text($"Ngày bắt đầu: {hopdonglaodong.NgayVaoLam?.ToString("dd/MM/yyyy") ?? "Không có thông tin"}"));

                        // Ngày kết thúc
                        Paragraph endDatePara = body.AppendChild(new Paragraph());
                        endDatePara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Left }, new SpacingBetweenLines() { Before = "120", After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }));
                        Run endDateRun = endDatePara.AppendChild(new Run());
                        endDateRun.AppendChild(defaultRunProperties.CloneNode(true));
                        endDateRun.AppendChild(new Text($"Ngày kết thúc: {hopdonglaodong.NgayKetThuc?.ToString("dd/MM/yyyy") ?? "Không có thông tin"}"));

                        // Trạng thái
                        string trangThaiText = hopdonglaodong.TrangThai switch
                        {
                            0 => "Đã hết hạn",
                            1 => "Đang hiệu lực",
                            2 => "Sắp đáo hạn",
                            _ => "Không xác định"
                        };
                        Paragraph statusPara = body.AppendChild(new Paragraph());
                        statusPara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Left }, new SpacingBetweenLines() { Before = "120", After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }));
                        Run statusRun = statusPara.AppendChild(new Run());
                        statusRun.AppendChild(defaultRunProperties.CloneNode(true));
                        statusRun.AppendChild(new Text($"Trạng thái: {trangThaiText}"));

                        // Khoảng cách trước phần chữ ký
                        for (int i = 0; i < 3; i++)
                        {
                            body.AppendChild(new Paragraph());
                        }

                        // Chữ ký: ĐẠI DIỆN CÔNG TY
                        Paragraph companySignPara = body.AppendChild(new Paragraph());
                        companySignPara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Left }, new SpacingBetweenLines() { Before = "120", After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }));
                        Run companySignRun = companySignPara.AppendChild(new Run());
                        companySignRun.AppendChild(new RunProperties(new Bold(), new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "26" }, new RunFonts() { Ascii = "Times New Roman", HighAnsi = "Times New Roman", EastAsia = "Times New Roman" }, new Languages() { Val = "vi-VN" }));
                        companySignRun.AppendChild(new Text("ĐẠI DIỆN CÔNG TY"));

                        Paragraph companySignNotePara = body.AppendChild(new Paragraph());
                        companySignNotePara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Left }, new SpacingBetweenLines() { Before = "120", After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }));
                        Run companySignNoteRun = companySignNotePara.AppendChild(new Run());
                        companySignNoteRun.AppendChild(new RunProperties(new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman", HighAnsi = "Times New Roman", EastAsia = "Times New Roman" }, new Languages() { Val = "vi-VN" }));
                        companySignNoteRun.AppendChild(new Text("(Ký và ghi rõ họ tên)"));

                        // Chữ ký: NGƯỜI LAO ĐỘNG
                        Paragraph employeeSignPara = body.AppendChild(new Paragraph());
                        employeeSignPara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Right }, new SpacingBetweenLines() { Before = "120", After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }));
                        Run employeeSignRun = employeeSignPara.AppendChild(new Run());
                        employeeSignRun.AppendChild(new RunProperties(new Bold(), new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "26" }, new RunFonts() { Ascii = "Times New Roman", HighAnsi = "Times New Roman", EastAsia = "Times New Roman" }, new Languages() { Val = "vi-VN" }));
                        employeeSignRun.AppendChild(new Text("NGƯỜI LAO ĐỘNG"));

                        Paragraph employeeSignNotePara = body.AppendChild(new Paragraph());
                        employeeSignNotePara.AppendChild(new ParagraphProperties(new Justification() { Val = JustificationValues.Right }, new SpacingBetweenLines() { Before = "120", After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }));
                        Run employeeSignNoteRun = employeeSignNotePara.AppendChild(new Run());
                        employeeSignNoteRun.AppendChild(new RunProperties(new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "24" }, new RunFonts() { Ascii = "Times New Roman", HighAnsi = "Times New Roman", EastAsia = "Times New Roman" }, new Languages() { Val = "vi-VN" }));
                        employeeSignNoteRun.AppendChild(new Text("(Ký và ghi rõ họ tên)"));

                        // Lưu tài liệu
                        mainPart.Document.Save();
                    }

                    // Đặt lại vị trí của stream trước khi trả về
                    stream.Position = 0;

                    // Trả về file Word để tải xuống
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.wordprocessingml.document", $"HopDongLaoDong_{hopdonglaodong.Id}_{hopdonglaodong.IdnhanVien}_{hopdonglaodong.IdnhanVienNavigation.HoTen}_{hopdonglaodong.NgayVaoLam}{hopdonglaodong.NgayKetThuc}.docx");
                }
            }
            catch (Exception ex)
            {
                // Ghi log lỗi để kiểm tra
                System.Diagnostics.Debug.WriteLine($"Lỗi khi tạo file Word: {ex.Message}");
                return StatusCode(500, "Có lỗi xảy ra khi tạo file Word: " + ex.Message);
            }
        }
        //Xuất file Excel
        [HttpGet]
        public IActionResult ExportHDLDExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("HopDongLaoDong");

                // Đặt tiêu đề cột
                string[] headers = new string[]
                {
                    "Mã hợp đồng", "Ngày vào làm", "Ngày kết thúc", "Lương cơ bản", "Họ tên", "Trạng thái"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }
                // Lấy dữ liệu từ database
                var hopdonglaodongs = _context.Hopdonglaodongs
                    .Include(n => n.IdnhanVienNavigation)
                    .ToList();

                // Kiểm tra nếu không có dữ liệu
                if (!hopdonglaodongs.Any())
                {
                    TempData["XuatExcelTB"] = "Không có hợp đồng nào để xuất Excel!";
                    RedirectToAction("XemHDLD");
                }
                // Điền dữ liệu
                int row = 2;
                int stt = 1;
                foreach (var hdld in hopdonglaodongs)
                {
                    worksheet.Cells[row, 1].Value = hdld.MaHd;
                    worksheet.Cells[row, 2].Value = hdld.NgayVaoLam;
                    worksheet.Cells[row, 3].Value = hdld.NgayKetThuc;
                    worksheet.Cells[row, 4].Value = hdld.LuongCb;
                    worksheet.Cells[row, 5].Value = hdld.IdnhanVienNavigation.HoTen;
                    worksheet.Cells[row, 6].Value = hdld.TrangThai;

                    row++;
                }

                // Định dạng
                using (var range = worksheet.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                }

                // Tự động điều chỉnh độ rộng cột
                worksheet.Cells[1, 1, row - 1, headers.Length].AutoFitColumns();


                // Định dạng ngày tháng
                worksheet.Cells[2, 2, row - 1, 2].Style.Numberformat.Format = "dd/mm/yyyy";
                worksheet.Cells[2, 3, row - 1, 3].Style.Numberformat.Format = "dd/mm/yyyy";

                // Chuẩn bị file để tải về
                var stream = new MemoryStream(package.GetAsByteArray());
                string fileName = $"HopDongLaoDong_TatCa_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
        [HttpGet]
        public IActionResult ExportHDLDExcelTheoTT(int? trangThai)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("HopDongLaoDong");

                // Đặt tiêu đề cột
                string[] headers = new string[]
                {
            "Mã hợp đồng", "Ngày vào làm", "Ngày kết thúc", "Lương cơ bản", "Họ tên", "Trạng thái"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }

                // Lấy dữ liệu từ database theo trạng thái
                var query = _context.Hopdonglaodongs
                    .Include(n => n.IdnhanVienNavigation)
                    .Where(l => l.TrangThai == trangThai)
                    .AsQueryable();


                // Lọc theo trạng thái nếu có giá trị
                if (trangThai.HasValue)
                {
                    query = query.Where(h => h.TrangThai == trangThai.Value);
                }

                var hopdonglaodongs = query.ToList();

                // Kiểm tra nếu không có dữ liệu khi trạng thái được chỉ định
                if (trangThai.HasValue && !hopdonglaodongs.Any())
                {
                    string tenTrangThai = trangThai.Value switch
                    {
                        0 => "Đã hết hạn",
                        1 => "Đang hiệu lực",
                        2 => "Sắp đáo hạn",
                        _ => trangThai.Value.ToString() // Fallback nếu không khớp
                    };
                    TempData["XuatExcelTB"] = $"Không có hợp đồng nào với trạng thái '{tenTrangThai}'";
                    return RedirectToAction("XemHDLD");
                }
                // Điền dữ liệu
                int row = 2;
                foreach (var hdld in hopdonglaodongs)
                {
                    worksheet.Cells[row, 1].Value = hdld.MaHd;
                    worksheet.Cells[row, 2].Value = hdld.NgayVaoLam;
                    worksheet.Cells[row, 3].Value = hdld.NgayKetThuc;
                    worksheet.Cells[row, 4].Value = hdld.LuongCb;
                    worksheet.Cells[row, 5].Value = hdld.IdnhanVienNavigation.HoTen;
                    // Chuyển đổi giá trị int? sang string để hiển thị
                    worksheet.Cells[row, 6].Value = hdld.TrangThai.HasValue ? hdld.TrangThai.Value.ToString() : "Chưa xác định";

                    row++;
                }

                // Định dạng tiêu đề
                using (var range = worksheet.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                }

                // Tự động điều chỉnh độ rộng cột
                worksheet.Cells[1, 1, row - 1, headers.Length].AutoFitColumns();

                // Định dạng ngày tháng
                worksheet.Cells[2, 2, row - 1, 2].Style.Numberformat.Format = "dd/mm/yyyy";
                worksheet.Cells[2, 3, row - 1, 3].Style.Numberformat.Format = "dd/mm/yyyy";

                // Chuẩn bị file để tải về
                var stream = new MemoryStream(package.GetAsByteArray());
                string tenTrangThaiFile = trangThai.HasValue ? trangThai.Value switch
                {
                    0 => "DaHetHan",
                    1 => "DangHieuLuc",
                    2 => "SapDaoHan",
                    _ => trangThai.Value.ToString() // Fallback nếu không khớp
                } : "TatCa";
                string fileName = $"HopDongLaoDong_{tenTrangThaiFile}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }



        //[HttpGet]
        //public IActionResult TinhLuong(int idNhanVien, int thang, int nam)
        //{
        //    // Kiểm tra tham số đầu vào
        //    if (idNhanVien <= 0 || thang < 1 || thang > 12 || nam < 2000)
        //    {
        //        return BadRequest("Thông tin đầu vào không hợp lệ.");
        //    }

        //    // Lấy thông tin nhân viên
        //    var nhanVien = _context.Nhanviens.FirstOrDefault(n => n.Id == idNhanVien);
        //    if (nhanVien == null)
        //    {
        //        return NotFound("Nhân viên không tồn tại.");
        //    }

        //    // Tạo model cho form
        //    var model = new TinhLuongViewModel
        //    {
        //        IdNhanVien = idNhanVien,
        //        Thang = thang,
        //        Nam = nam,
        //        NgayChi = DateTime.Now,
        //        LuongCoBan = nhanVien.LuongCoBan ?? 10000000, // Giả định có trường LuongCoBan trong Nhanvien
        //        DanhSachKhenThuong = _context.Khenthuongs
        //            .Select(k => new LuongKhenThuongViewModel
        //            {
        //                IdKhenThuong = k.Id,
        //                TenKhenThuong = k.LyDo,
        //                SoTien = k.SoTienMacDinh ?? 0,
        //                IsSelected = false
        //            }).ToList(),
        //        DanhSachPhuCap = _context.Phucaps
        //            .Select(p => new LuongPhuCapViewModel
        //            {
        //                IdPhuCap = p.Id,
        //                TenPhuCap = p.LyDo,
        //                SoTien = p.SoTienMacDinh ?? 0,
        //                IsSelected = false
        //            }).ToList(),
        //        DanhSachKhoanTru = _context.Khoantrus
        //            .Select(k => new LuongKhoanTruViewModel
        //            {
        //                IdKhoanTru = k.Id,
        //                TenKhoanTru = k.LyDo,
        //                SoTien = k.SoTienMacDinh ?? 0,
        //                IsSelected = false
        //            }).ToList()
        //    };

        //    GetData();
        //    return View(model);
        //}

        //[HttpPost]
        //public IActionResult TinhLuong(TinhLuongViewModel input)
        //{
        //    if (input == null)
        //    {
        //        return Content("Input is null");
        //    }

        //    // Cập nhật SelectedIds
        //    input.SelectedKhenThuongIds = input.DanhSachKhenThuong
        //        .Where(k => k.IsSelected)
        //        .Select(k => k.IdKhenThuong)
        //        .ToArray() ?? Array.Empty<int>();
        //    input.SelectedPhuCapIds = input.DanhSachPhuCap
        //        .Where(p => p.IsSelected)
        //        .Select(p => p.IdPhuCap)
        //        .ToArray() ?? Array.Empty<int>();
        //    input.SelectedKhoanTruIds = input.DanhSachKhoanTru
        //        .Where(k => k.IsSelected)
        //        .Select(k => k.IdKhoanTru)
        //        .ToArray() ?? Array.Empty<int>();

        //    var nhanVien = _context.Nhanviens.FirstOrDefault(n => n.Id == input.IdNhanVien);
        //    if (nhanVien == null)
        //    {
        //        return Content("Nhân viên không tồn tại");
        //    }

        //    // Tính số ngày chấm công
        //    var soNgayChamCong = _context.Diemdanhs
        //        .Count(d => d.IdnhanVien == input.IdNhanVien
        //                 && d.TglamViec.HasValue
        //                 && d.TglamViec.Value.Month == input.Thang
        //                 && d.TglamViec.Value.Year == input.Nam);

        //    ViewBag.soNgayChamCong = soNgayChamCong;

        //    // Tính số ngày làm việc trừ Chủ nhật
        //    int soNgayPhaiLamViec = GetWorkingDaysInMonth(input.Nam, input.Thang);
        //    ViewBag.soNgayPhaiLamViec = soNgayPhaiLamViec;
        //    // Lương cơ bản theo ngày
        //    double luongCoBan = input.LuongCoBan; // Lương tháng
        //    double tongLuongCoBan = (luongCoBan / soNgayPhaiLamViec) * soNgayChamCong;

        //    var luong = new Luong
        //    {
        //        IdnhanVien = input.IdNhanVien,
        //        TongThuNhap = 0,
        //        NgayChi = DateTime.Now,
        //        Thang = input.Thang,
        //        Nam = input.Nam,
        //        TrangThai = 1
        //    };
        //    _context.Luongs.Add(luong);
        //    _context.SaveChanges();

        //    var khenThuongList = input.DanhSachKhenThuong
        //        .Where(k => input.SelectedKhenThuongIds.Contains(k.IdKhenThuong))
        //        .Select(k => new LuongKhenthuong
        //        {
        //            Idluong = luong.Id,
        //            IdkhenThuong = k.IdKhenThuong,
        //            SoTien = k.SoTien
        //        }).ToList();
        //    _context.LuongKhenthuongs.AddRange(khenThuongList);

        //    var phuCapList = input.DanhSachPhuCap
        //        .Where(p => input.SelectedPhuCapIds.Contains(p.IdPhuCap))
        //        .Select(p => new LuongPhucap
        //        {
        //            Idluong = luong.Id,
        //            IdtenPhuCap = p.IdPhuCap,
        //            SoTien = p.SoTien
        //        }).ToList();
        //    _context.LuongPhucaps.AddRange(phuCapList);

        //    var khoanTruList = input.DanhSachKhoanTru
        //        .Where(k => input.SelectedKhoanTruIds.Contains(k.IdKhoanTru))
        //        .Select(k => new LuongKhoantru
        //        {
        //            Idluong = luong.Id,
        //            IdkhoanTru = k.IdKhoanTru,
        //            SoTien = k.SoTien
        //        }).ToList();
        //    _context.LuongKhoantrus.AddRange(khoanTruList);

        //    double tongKhenThuong = khenThuongList.Sum(k => k.SoTien);
        //    double tongPhuCap = phuCapList.Sum(p => p.SoTien);
        //    double tongKhoanTru = khoanTruList.Sum(k => k.SoTien);
        //    luong.TongThuNhap = tongLuongCoBan + tongKhenThuong + tongPhuCap - tongKhoanTru;

        //    _context.SaveChanges();

        //    var luongViewModel = new LuongViewModel
        //    {
        //        Id = luong.Id,
        //        IdNhanVien = input.IdNhanVien,
        //        MaNhanVien = nhanVien.MaNv,
        //        TenNhanVien = nhanVien.HoTen,
        //        LuongCoBan = (int)nhanVien.LuongCoBan,
        //        TongThuNhap = (double)luong.TongThuNhap,
        //        NgayChi = luong.NgayChi,
        //        Thang = input.Thang,
        //        Nam = input.Nam,
        //        TrangThai = luong.TrangThai,
        //        DanhSachKhenThuong = khenThuongList.Select(k => new LuongKhenThuongViewModel
        //        {
        //            IdLuong = k.Idluong,
        //            IdKhenThuong = k.IdkhenThuong,
        //            TenKhenThuong = _context.Khenthuongs.Where(kt => kt.Id == k.IdkhenThuong).Select(kt => kt.LyDo).FirstOrDefault(),
        //            SoTien = k.SoTien,
        //            IsSelected = true
        //        }).ToList(),
        //        DanhSachPhuCap = phuCapList.Select(p => new LuongPhuCapViewModel
        //        {
        //            IdLuong = p.Idluong,
        //            IdPhuCap = p.IdtenPhuCap,
        //            TenPhuCap = _context.Phucaps.Where(pc => pc.Id == p.IdtenPhuCap).Select(pc => pc.LyDo).FirstOrDefault(),
        //            SoTien = p.SoTien,
        //            IsSelected = true
        //        }).ToList(),
        //        DanhSachKhoanTru = khoanTruList.Select(k => new LuongKhoanTruViewModel
        //        {
        //            IdLuong = k.Idluong,
        //            IdKhoanTru = k.IdkhoanTru,
        //            TenKhoanTru = _context.Khoantrus.Where(kt => kt.Id == k.IdkhoanTru).Select(kt => kt.LyDo).FirstOrDefault(),
        //            SoTien = k.SoTien,
        //            IsSelected = true
        //        }).ToList()
        //    };

        //    GetData();
        //    return View("KetQuaTinhLuong", luongViewModel);
        //}
        private int GetWorkingDaysInMonth(int year, int month)
        {
            int daysInMonth = DateTime.DaysInMonth(year, month); // Tổng số ngày trong tháng
            int workingDays = 0;

            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(year, month, day);
                if (date.DayOfWeek != DayOfWeek.Sunday) // Bỏ qua Chủ nhật
                {
                    workingDays++;
                }
            }

            return workingDays;
        }
        public List<LuongViewModel> XemLichSuTinhLuong(int idNhanVien)
        {
            var lichSuLuong = _context.Luongs
                .Where(l => l.IdnhanVien == idNhanVien)
                .Select(l => new LuongViewModel
                {
                    Id = l.Id,
                    TongThuNhap = (double)l.TongThuNhap,
                    NgayChi = l.NgayChi,
                    Thang = l.Thang,
                    Nam = l.Nam,
                    TrangThai = l.TrangThai,
                    IdNhanVien = l.IdnhanVien,
                    MaNhanVien = l.IdnhanVienNavigation.MaNv,
                    TenNhanVien = l.IdnhanVienNavigation.HoTen,
                    LuongCoBan = (int)l.IdnhanVienNavigation.LuongCoBan,
                    DanhSachKhenThuong = (from lk in _context.LuongKhenthuongs
                                          join kt in _context.Khenthuongs on lk.IdkhenThuong equals kt.Id
                                          where lk.Idluong == l.Id
                                          select new LuongKhenThuongViewModel
                                          {
                                              IdLuong = lk.Idluong,
                                              IdKhenThuong = lk.IdkhenThuong,
                                              TenKhenThuong = kt.LyDo,
                                              SoTien = lk.SoTien,
                                              IsSelected = true
                                          }).ToList(),
                    DanhSachPhuCap = (from lp in _context.LuongPhucaps
                                      join pc in _context.Phucaps on lp.IdtenPhuCap equals pc.Id
                                      where lp.Idluong == l.Id
                                      select new LuongPhuCapViewModel
                                      {
                                          IdLuong = lp.Idluong,
                                          IdPhuCap = lp.IdtenPhuCap,
                                          TenPhuCap = pc.LyDo,
                                          SoTien = lp.SoTien,
                                          IsSelected = true
                                      }).ToList(),
                    DanhSachKhoanTru = (from lk in _context.LuongKhoantrus
                                        join kt in _context.Khoantrus on lk.IdkhoanTru equals kt.Id
                                        where lk.Idluong == l.Id
                                        select new LuongKhoanTruViewModel
                                        {
                                            IdLuong = lk.Idluong,
                                            IdKhoanTru = lk.IdkhoanTru,
                                            TenKhoanTru = kt.LyDo,
                                            SoTien = lk.SoTien,
                                            IsSelected = true
                                        }).ToList()
                })
                .OrderByDescending(l => l.Nam)
                .ThenByDescending(l => l.Thang)
                .ToList();

            return lichSuLuong;
        }
        [HttpGet]
        public IActionResult XemLichSu(int idNhanVien, int pageNumber = 1, int pageSize = 10)
        {
            // Kiểm tra tham số đầu vào
            if (idNhanVien <= 0)
            {
                return BadRequest("ID nhân viên không hợp lệ.");
            }

            // Kiểm tra nhân viên tồn tại
            var nhanVien = _context.Nhanviens.FirstOrDefault(n => n.Id == idNhanVien);
            if (nhanVien == null)
            {
                return NotFound("Nhân viên không tồn tại.");
            }
            // Truy vấn tổng số bản ghi trước khi phân trang
            var totalRecords = _context.Luongs.Count(l => l.IdnhanVien == idNhanVien);
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            // Truy vấn lịch sử tính lương từ CSDL
            // Truy vấn lịch sử tính lương từ CSDL với phân trang
            var lichSu = _context.Luongs
                .Where(l => l.IdnhanVien == idNhanVien)
                .OrderByDescending(l => l.Nam)
                .ThenByDescending(l => l.Thang)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LuongViewModel
                {
                    Id = l.Id,
                    TongThuNhap = (double)l.TongThuNhap,
                    NgayChi = l.NgayChi,
                    Thang = l.Thang,
                    Nam = l.Nam,
                    TrangThai = l.TrangThai,
                    IdNhanVien = l.IdnhanVien,
                    MaNhanVien = nhanVien.MaNv,
                    TenNhanVien = nhanVien.HoTen,
                    LuongCoBan = (int)nhanVien.LuongCoBan,
                    DanhSachKhenThuong = (from lk in _context.LuongKhenthuongs
                                          join kt in _context.Khenthuongs on lk.IdkhenThuong equals kt.Id
                                          where lk.Idluong == l.Id
                                          select new LuongKhenThuongViewModel
                                          {
                                              IdLuong = lk.Idluong,
                                              IdKhenThuong = lk.IdkhenThuong,
                                              TenKhenThuong = kt.LyDo,
                                              SoTien = lk.SoTien,
                                              IsSelected = true
                                          }).ToList(),
                    DanhSachPhuCap = (from lp in _context.LuongPhucaps
                                      join pc in _context.Phucaps on lp.IdtenPhuCap equals pc.Id
                                      where lp.Idluong == l.Id
                                      select new LuongPhuCapViewModel
                                      {
                                          IdLuong = lp.Idluong,
                                          IdPhuCap = lp.IdtenPhuCap,
                                          TenPhuCap = pc.LyDo,
                                          SoTien = lp.SoTien,
                                          IsSelected = true
                                      }).ToList(),
                    DanhSachKhoanTru = (from lk in _context.LuongKhoantrus
                                        join kt in _context.Khoantrus on lk.IdkhoanTru equals kt.Id
                                        where lk.Idluong == l.Id
                                        select new LuongKhoanTruViewModel
                                        {
                                            IdLuong = lk.Idluong,
                                            IdKhoanTru = lk.IdkhoanTru,
                                            TenKhoanTru = kt.LyDo,
                                            SoTien = lk.SoTien,
                                            IsSelected = true
                                        }).ToList()
                })
                .ToList();

            // Truyền dữ liệu phân trang qua ViewBag
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRecords = totalRecords;
            ViewBag.TotalPages = totalPages;
            ViewBag.IdNhanVien = idNhanVien;

            // Trả về view với danh sách lịch sử
            GetData();
            return View(lichSu);
        }

        [HttpGet]
        public IActionResult LocLuongTheoTTCaNhan(int idNhanVien, int trangThaiFilter = -1, int pageNumber = 1, int pageSize = 10)
        {
            // Kiểm tra tham số đầu vào
            if (idNhanVien <= 0)
            {
                return BadRequest("ID nhân viên không hợp lệ.");
            }

            // Kiểm tra nhân viên tồn tại
            var nhanVien = _context.Nhanviens.FirstOrDefault(n => n.Id == idNhanVien);
            if (nhanVien == null)
            {
                return NotFound("Nhân viên không tồn tại.");
            }

            // Truy vấn lịch sử lương theo trạng thái và phân trang
            var query = _context.Luongs
                .Where(l => l.IdnhanVien == idNhanVien && l.TrangThai == trangThaiFilter);

            // Tổng số bản ghi
            int totalRecords = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            // Phân trang
            var lichSu = query
                .OrderByDescending(l => l.Nam)
                .ThenByDescending(l => l.Thang)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LuongViewModel
                {
                    Id = l.Id,
                    TongThuNhap = (double)l.TongThuNhap,
                    NgayChi = l.NgayChi,
                    Thang = l.Thang,
                    Nam = l.Nam,
                    TrangThai = l.TrangThai,
                    IdNhanVien = l.IdnhanVien,
                    MaNhanVien = nhanVien.MaNv,
                    TenNhanVien = nhanVien.HoTen,
                    LuongCoBan = (int)nhanVien.LuongCoBan,
                    DanhSachKhenThuong = (from lk in _context.LuongKhenthuongs
                                          join kt in _context.Khenthuongs on lk.IdkhenThuong equals kt.Id
                                          where lk.Idluong == l.Id
                                          select new LuongKhenThuongViewModel
                                          {
                                              IdLuong = lk.Idluong,
                                              IdKhenThuong = lk.IdkhenThuong,
                                              TenKhenThuong = kt.LyDo,
                                              SoTien = lk.SoTien,
                                              IsSelected = true
                                          }).ToList(),
                    DanhSachPhuCap = (from lp in _context.LuongPhucaps
                                      join pc in _context.Phucaps on lp.IdtenPhuCap equals pc.Id
                                      where lp.Idluong == l.Id
                                      select new LuongPhuCapViewModel
                                      {
                                          IdLuong = lp.Idluong,
                                          IdPhuCap = lp.IdtenPhuCap,
                                          TenPhuCap = pc.LyDo,
                                          SoTien = lp.SoTien,
                                          IsSelected = true
                                      }).ToList(),
                    DanhSachKhoanTru = (from lk in _context.LuongKhoantrus
                                        join kt in _context.Khoantrus on lk.IdkhoanTru equals kt.Id
                                        where lk.Idluong == l.Id
                                        select new LuongKhoanTruViewModel
                                        {
                                            IdLuong = lk.Idluong,
                                            IdKhoanTru = lk.IdkhoanTru,
                                            TenKhoanTru = kt.LyDo,
                                            SoTien = lk.SoTien,
                                            IsSelected = true
                                        }).ToList()
                })
                .ToList();



            // Truyền dữ liệu phân trang qua ViewBag
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRecords = totalRecords;
            ViewBag.TotalPages = totalPages;
            ViewBag.IdNhanVien = idNhanVien;
            ViewBag.TrangThaiFilter = trangThaiFilter;

            GetData();
            // Trả về View
            return View("LichSuLuong", lichSu);
        }
        [HttpGet]
        public IActionResult TimKiemLuongCaNhan(int idNhanVien, int? thang, int? nam, int pageNumber = 1, int pageSize = 10)
        {
            var query = _context.Luongs.AsQueryable();

            // Kiểm tra tham số đầu vào
            if (idNhanVien <= 0)
            {
                return BadRequest("ID nhân viên không hợp lệ.");
            }

            // Kiểm tra nhân viên tồn tại
            var nhanVien = _context.Nhanviens.FirstOrDefault(n => n.Id == idNhanVien);
            if (nhanVien == null)
            {
                return NotFound("Nhân viên không tồn tại.");
            }

            // Lọc theo tháng nếu có
            if (thang.HasValue)
            {
                query = query.Where(l => l.IdnhanVien == idNhanVien || l.Thang == thang.Value);
            }

            // Lọc theo năm nếu có
            if (nam.HasValue)
            {
                query = query.Where(l => l.IdnhanVien == idNhanVien || l.Nam == nam.Value);
            }

            // Tính tổng số bản ghi sau khi lọc
            int totalRecords = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            // Phân trang
            var lichSu = query
                .OrderByDescending(l => l.Nam)
                .ThenByDescending(l => l.Thang)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LuongViewModel
                {
                    Id = l.Id,
                    TongThuNhap = (double)l.TongThuNhap,
                    NgayChi = l.NgayChi,
                    Thang = l.Thang,
                    Nam = l.Nam,
                    TrangThai = l.TrangThai,
                    IdNhanVien = l.IdnhanVien,
                    MaNhanVien = l.IdnhanVienNavigation.MaNv,
                    TenNhanVien = l.IdnhanVienNavigation.HoTen,
                    DanhSachKhenThuong = (from lk in _context.LuongKhenthuongs
                                          join kt in _context.Khenthuongs on lk.IdkhenThuong equals kt.Id
                                          where lk.Idluong == l.Id
                                          select new LuongKhenThuongViewModel
                                          {
                                              IdLuong = lk.Idluong,
                                              IdKhenThuong = lk.IdkhenThuong,
                                              TenKhenThuong = kt.LyDo,
                                              SoTien = lk.SoTien,
                                              IsSelected = true
                                          }).ToList(),
                    DanhSachPhuCap = (from lp in _context.LuongPhucaps
                                      join pc in _context.Phucaps on lp.IdtenPhuCap equals pc.Id
                                      where lp.Idluong == l.Id
                                      select new LuongPhuCapViewModel
                                      {
                                          IdLuong = lp.Idluong,
                                          IdPhuCap = lp.IdtenPhuCap,
                                          TenPhuCap = pc.LyDo,
                                          SoTien = lp.SoTien,
                                          IsSelected = true
                                      }).ToList(),
                    DanhSachKhoanTru = (from lk in _context.LuongKhoantrus
                                        join kt in _context.Khoantrus on lk.IdkhoanTru equals kt.Id
                                        where lk.Idluong == l.Id
                                        select new LuongKhoanTruViewModel
                                        {
                                            IdLuong = lk.Idluong,
                                            IdKhoanTru = lk.IdkhoanTru,
                                            TenKhoanTru = kt.LyDo,
                                            SoTien = lk.SoTien,
                                            IsSelected = true
                                        }).ToList()
                })
                .ToList();

            // Truyền dữ liệu phân trang qua ViewBag
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRecords = totalRecords;
            ViewBag.TotalPages = totalPages;
            ViewBag.IdNhanVien = idNhanVien;
            ViewBag.Thang = thang;
            ViewBag.Nam = nam;

            GetData();
            return View("TimKiemLichSu", lichSu);
        }
        [HttpGet]
        public IActionResult XemChiTietLuong(int idLuong)
        {
            // Kiểm tra tham số đầu vào
            if (idLuong <= 0)
            {
                return BadRequest("ID lương không hợp lệ.");
            }

            // Truy vấn bảng lương
            var luong = _context.Luongs.FirstOrDefault(l => l.Id == idLuong);
            if (luong == null)
            {
                return NotFound("Bảng lương không tồn tại.");
            }

            // Lấy thông tin nhân viên
            var nhanVien = _context.Nhanviens.FirstOrDefault(n => n.Id == luong.IdnhanVien);
            if (nhanVien == null)
            {
                return NotFound("Nhân viên không tồn tại.");
            }

            // Lấy danh sách khen thưởng
            var danhSachKhenThuong = (from lk in _context.LuongKhenthuongs
                                      join kt in _context.Khenthuongs on lk.IdkhenThuong equals kt.Id
                                      where lk.Idluong == idLuong
                                      select new LuongKhenThuongViewModel
                                      {
                                          IdLuong = lk.Idluong,
                                          IdKhenThuong = lk.IdkhenThuong,
                                          TenKhenThuong = kt.LyDo,
                                          SoTien = lk.SoTien,
                                          IsSelected = true
                                      }).ToList();

            // Lấy danh sách phụ cấp
            var danhSachPhuCap = (from lp in _context.LuongPhucaps
                                  join pc in _context.Phucaps on lp.IdtenPhuCap equals pc.Id
                                  where lp.Idluong == idLuong
                                  select new LuongPhuCapViewModel
                                  {
                                      IdLuong = lp.Idluong,
                                      IdPhuCap = lp.IdtenPhuCap,
                                      TenPhuCap = pc.LyDo,
                                      SoTien = lp.SoTien,
                                      IsSelected = true
                                  }).ToList();

            // Lấy danh sách khoản trừ
            var danhSachKhoanTru = (from lk in _context.LuongKhoantrus
                                    join kt in _context.Khoantrus on lk.IdkhoanTru equals kt.Id
                                    where lk.Idluong == idLuong
                                    select new LuongKhoanTruViewModel
                                    {
                                        IdLuong = lk.Idluong,
                                        IdKhoanTru = lk.IdkhoanTru,
                                        TenKhoanTru = kt.LyDo,
                                        SoTien = lk.SoTien,
                                        IsSelected = true
                                    }).ToList();

            // Tạo ViewModel để truyền dữ liệu sang View
            var chiTietLuongViewModel = new LuongViewModel
            {
                Id = luong.Id,
                IdNhanVien = nhanVien.Id,
                MaNhanVien = nhanVien.MaNv,
                TenNhanVien = nhanVien.HoTen,
                TongThuNhap = (double)luong.TongThuNhap,
                NgayChi = luong.NgayChi,
                Thang = luong.Thang,
                Nam = luong.Nam,
                TrangThai = luong.TrangThai,
                DanhSachKhenThuong = danhSachKhenThuong,
                DanhSachPhuCap = danhSachPhuCap,
                DanhSachKhoanTru = danhSachKhoanTru
            };

            GetData();
            // Trả về View hiển thị chi tiết bảng lương
            return View("ChiTietLuong", chiTietLuongViewModel);
        }

        [HttpGet]
        public IActionResult NhapThongTinTinhLuong()
        {
            var model = new NhapThongTinTinhLuongViewModel
            {
                DanhSachNhanVien = _context.Nhanviens.ToList() // Lấy tất cả nhân viên từ CSDL
            };
            GetData();
            return View(model);
        }
        [HttpGet]
        public IActionResult XemTatCaLichSu(int pageNumber = 1, int pageSize = 10)
        {
            var query = _context.Luongs.AsQueryable();

            int totalRecords = query.Count(); // Tổng số bản ghi
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize); // Tổng số trang

            var tatCaLichSu = query
                .OrderByDescending(l => l.Nam)
                .ThenByDescending(l => l.Thang)
                .Skip((pageNumber - 1) * pageSize) // Bỏ qua dữ liệu trang trước
                .Take(pageSize) // Lấy số lượng dữ liệu theo pageSize
                .Select(l => new LuongViewModel
                {
                    Id = l.Id,
                    TongThuNhap = (double)l.TongThuNhap,
                    NgayChi = l.NgayChi,
                    Thang = l.Thang,
                    Nam = l.Nam,
                    TrangThai = l.TrangThai,
                    IdNhanVien = l.IdnhanVien,
                    MaNhanVien = l.IdnhanVienNavigation.MaNv,
                    TenNhanVien = l.IdnhanVienNavigation.HoTen,
                    DanhSachKhenThuong = (from lk in _context.LuongKhenthuongs
                                          join kt in _context.Khenthuongs on lk.IdkhenThuong equals kt.Id
                                          where lk.Idluong == l.Id
                                          select new LuongKhenThuongViewModel
                                          {
                                              IdLuong = lk.Idluong,
                                              IdKhenThuong = lk.IdkhenThuong,
                                              TenKhenThuong = kt.LyDo,
                                              SoTien = lk.SoTien,
                                              IsSelected = true
                                          }).ToList(),
                    DanhSachPhuCap = (from lp in _context.LuongPhucaps
                                      join pc in _context.Phucaps on lp.IdtenPhuCap equals pc.Id
                                      where lp.Idluong == l.Id
                                      select new LuongPhuCapViewModel
                                      {
                                          IdLuong = lp.Idluong,
                                          IdPhuCap = lp.IdtenPhuCap,
                                          TenPhuCap = pc.LyDo,
                                          SoTien = lp.SoTien,
                                          IsSelected = true
                                      }).ToList(),
                    DanhSachKhoanTru = (from lk in _context.LuongKhoantrus
                                        join kt in _context.Khoantrus on lk.IdkhoanTru equals kt.Id
                                        where lk.Idluong == l.Id
                                        select new LuongKhoanTruViewModel
                                        {
                                            IdLuong = lk.Idluong,
                                            IdKhoanTru = lk.IdkhoanTru,
                                            TenKhoanTru = kt.LyDo,
                                            SoTien = lk.SoTien,
                                            IsSelected = true
                                        }).ToList()
                })
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;

            GetData();
            return View("XemTatCaLichSu", tatCaLichSu);
        }
        [HttpGet]
        public IActionResult LocLuongTheoTTPBView(int trangThaiFilter = -1, int phongBanFilter = -1, int pageNumber = 1, int pageSize = 10)
        {
            var query = _context.Luongs.AsQueryable();
            // Áp dụng bộ lọc khi bấm nút "Lọc"
            if (trangThaiFilter != -1)
            {
                query = query.Where(l => l.TrangThai == trangThaiFilter);
            }

            if (phongBanFilter != -1)
            {
                query = query.Where(l => l.IdnhanVienNavigation.IdphongBan == phongBanFilter);
            }
            // Không áp dụng bộ lọc khi truy cập GET, hiển thị toàn bộ dữ liệu
            int totalRecords = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            var lichSuLuong = query
                .OrderByDescending(l => l.Nam)
                .ThenByDescending(l => l.Thang)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LuongViewModel
                {
                    Id = l.Id,
                    TongThuNhap = (double)l.TongThuNhap,
                    NgayChi = l.NgayChi,
                    Thang = l.Thang,
                    Nam = l.Nam,
                    TrangThai = l.TrangThai,
                    IdNhanVien = l.IdnhanVien,
                    MaNhanVien = l.IdnhanVienNavigation.MaNv,
                    TenNhanVien = l.IdnhanVienNavigation.HoTen,
                    DanhSachKhenThuong = (from lk in _context.LuongKhenthuongs
                                          join kt in _context.Khenthuongs on lk.IdkhenThuong equals kt.Id
                                          where lk.Idluong == l.Id
                                          select new LuongKhenThuongViewModel
                                          {
                                              IdLuong = lk.Idluong,
                                              IdKhenThuong = lk.IdkhenThuong,
                                              TenKhenThuong = kt.LyDo,
                                              SoTien = lk.SoTien,
                                              IsSelected = true
                                          }).ToList(),
                    DanhSachPhuCap = (from lp in _context.LuongPhucaps
                                      join pc in _context.Phucaps on lp.IdtenPhuCap equals pc.Id
                                      where lp.Idluong == l.Id
                                      select new LuongPhuCapViewModel
                                      {
                                          IdLuong = lp.Idluong,
                                          IdPhuCap = lp.IdtenPhuCap,
                                          TenPhuCap = pc.LyDo,
                                          SoTien = lp.SoTien,
                                          IsSelected = true
                                      }).ToList(),
                    DanhSachKhoanTru = (from lk in _context.LuongKhoantrus
                                        join kt in _context.Khoantrus on lk.IdkhoanTru equals kt.Id
                                        where lk.Idluong == l.Id
                                        select new LuongKhoanTruViewModel
                                        {
                                            IdLuong = lk.Idluong,
                                            IdKhoanTru = lk.IdkhoanTru,
                                            TenKhoanTru = kt.LyDo,
                                            SoTien = lk.SoTien,
                                            IsSelected = true
                                        }).ToList()
                })
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;
            ViewBag.TrangThaiFilter = trangThaiFilter;
            ViewBag.PhongBanFilter = phongBanFilter;
            ViewBag.soluongloc = totalRecords;

            GetData();
            return View("LocLuongTheoTTPBView", lichSuLuong);
        }

        [HttpPost]
        public IActionResult LocLuongTheoTTPB(int trangThaiFilter = -1, int phongBanFilter = -1, int pageNumber = 1, int pageSize = 10)
        {
            var query = _context.Luongs.AsQueryable();

            // Áp dụng bộ lọc khi bấm nút "Lọc"
            if (trangThaiFilter != -1)
            {
                query = query.Where(l => l.TrangThai == trangThaiFilter);
            }

            if (phongBanFilter != -1)
            {
                query = query.Where(l => l.IdnhanVienNavigation.IdphongBan == phongBanFilter);
            }

            int totalRecords = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            var lichSuLuong = query
                .OrderByDescending(l => l.Nam)
                .ThenByDescending(l => l.Thang)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LuongViewModel
                {
                    Id = l.Id,
                    TongThuNhap = (double)l.TongThuNhap,
                    NgayChi = l.NgayChi,
                    Thang = l.Thang,
                    Nam = l.Nam,
                    TrangThai = l.TrangThai,
                    IdNhanVien = l.IdnhanVien,
                    MaNhanVien = l.IdnhanVienNavigation.MaNv,
                    TenNhanVien = l.IdnhanVienNavigation.HoTen,
                    DanhSachKhenThuong = (from lk in _context.LuongKhenthuongs
                                          join kt in _context.Khenthuongs on lk.IdkhenThuong equals kt.Id
                                          where lk.Idluong == l.Id
                                          select new LuongKhenThuongViewModel
                                          {
                                              IdLuong = lk.Idluong,
                                              IdKhenThuong = lk.IdkhenThuong,
                                              TenKhenThuong = kt.LyDo,
                                              SoTien = lk.SoTien,
                                              IsSelected = true
                                          }).ToList(),
                    DanhSachPhuCap = (from lp in _context.LuongPhucaps
                                      join pc in _context.Phucaps on lp.IdtenPhuCap equals pc.Id
                                      where lp.Idluong == l.Id
                                      select new LuongPhuCapViewModel
                                      {
                                          IdLuong = lp.Idluong,
                                          IdPhuCap = lp.IdtenPhuCap,
                                          TenPhuCap = pc.LyDo,
                                          SoTien = lp.SoTien,
                                          IsSelected = true
                                      }).ToList(),
                    DanhSachKhoanTru = (from lk in _context.LuongKhoantrus
                                        join kt in _context.Khoantrus on lk.IdkhoanTru equals kt.Id
                                        where lk.Idluong == l.Id
                                        select new LuongKhoanTruViewModel
                                        {
                                            IdLuong = lk.Idluong,
                                            IdKhoanTru = lk.IdkhoanTru,
                                            TenKhoanTru = kt.LyDo,
                                            SoTien = lk.SoTien,
                                            IsSelected = true
                                        }).ToList()
                })
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;
            ViewBag.TrangThaiFilter = trangThaiFilter;
            ViewBag.PhongBanFilter = phongBanFilter;
            ViewBag.soluongloc = totalRecords;

            GetData();
            return RedirectToAction("LocLuongTheoTTPBView", new { trangThaiFilter, phongBanFilter, pageNumber, pageSize });
        }
        [HttpGet]
        public IActionResult TimKiemLuong(string TuKhoa, int? thang, int? nam, int pageNumber = 1, int pageSize = 10)
        {
            var query = _context.Luongs.AsQueryable();

            // Tìm kiếm theo tên nhân viên hoặc tháng/năm
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                query = query.Where(l =>
                    l.IdnhanVienNavigation.HoTen.Contains(TuKhoa) ||
                    l.IdnhanVienNavigation.MaNv.Contains(TuKhoa));
            }
            // Lọc theo tháng nếu có
            if (thang.HasValue)
            {
                query = query.Where(l => l.Thang == thang.Value);
            }

            // Lọc theo năm nếu có
            if (nam.HasValue)
            {
                query = query.Where(l => l.Nam == nam.Value);
            }
            // Tính tổng số bản ghi
            int totalRecords = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            // Phân trang
            var lichSu = query
                .OrderByDescending(l => l.Nam)
                .ThenByDescending(l => l.Thang)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LuongViewModel
                {
                    Id = l.Id,
                    TongThuNhap = (double)l.TongThuNhap,
                    NgayChi = l.NgayChi,
                    Thang = l.Thang,
                    Nam = l.Nam,
                    TrangThai = l.TrangThai,
                    IdNhanVien = l.IdnhanVien,
                    MaNhanVien = l.IdnhanVienNavigation.MaNv,
                    TenNhanVien = l.IdnhanVienNavigation.HoTen,
                    DanhSachKhenThuong = (from lk in _context.LuongKhenthuongs
                                          join kt in _context.Khenthuongs on lk.IdkhenThuong equals kt.Id
                                          where lk.Idluong == l.Id
                                          select new LuongKhenThuongViewModel
                                          {
                                              IdLuong = lk.Idluong,
                                              IdKhenThuong = lk.IdkhenThuong,
                                              TenKhenThuong = kt.LyDo,
                                              SoTien = lk.SoTien,
                                              IsSelected = true
                                          }).ToList(),
                    DanhSachPhuCap = (from lp in _context.LuongPhucaps
                                      join pc in _context.Phucaps on lp.IdtenPhuCap equals pc.Id
                                      where lp.Idluong == l.Id
                                      select new LuongPhuCapViewModel
                                      {
                                          IdLuong = lp.Idluong,
                                          IdPhuCap = lp.IdtenPhuCap,
                                          TenPhuCap = pc.LyDo,
                                          SoTien = lp.SoTien,
                                          IsSelected = true
                                      }).ToList(),
                    DanhSachKhoanTru = (from lk in _context.LuongKhoantrus
                                        join kt in _context.Khoantrus on lk.IdkhoanTru equals kt.Id
                                        where lk.Idluong == l.Id
                                        select new LuongKhoanTruViewModel
                                        {
                                            IdLuong = lk.Idluong,
                                            IdKhoanTru = lk.IdkhoanTru,
                                            TenKhoanTru = kt.LyDo,
                                            SoTien = lk.SoTien,
                                            IsSelected = true
                                        }).ToList()
                })
                .ToList();

            // Truyền dữ liệu phân trang qua ViewBag
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRecords = totalRecords;
            ViewBag.TotalPages = totalPages;
            ViewBag.TuKhoa = TuKhoa;
            ViewBag.Thang = thang;
            ViewBag.Nam = nam;

            GetData();
            return View("TimKiemTatCaLichSu", lichSu);
        }
        public async Task<IActionResult> DuyetLuong(int? idLuong)
        {
            // Tìm khách hàng theo email
            var luong = await _context.Luongs
                .Include(h => h.IdnhanVienNavigation)
                .FirstOrDefaultAsync(m => m.Id == idLuong);

            luong.TrangThai = 2;

            if (ModelState.IsValid)
            {
                _context.Update(luong);
                await _context.SaveChangesAsync();
                TempData["DuyetLuong"] = "Lương đã được duyệt!";
            }

            // Chuyển hướng về trang thông tin khách hàng
            return RedirectToAction(nameof(XemTatCaLichSu));
        }
        public async Task<IActionResult> KhongDuyetLuong(int? idLuong)
        {
            // Tìm khách hàng theo email
            var luong = await _context.Luongs
                .Include(h => h.IdnhanVienNavigation)
                .FirstOrDefaultAsync(m => m.Id == idLuong);

            luong.TrangThai = 1;

            if (ModelState.IsValid)
            {
                _context.Update(luong);
                await _context.SaveChangesAsync();
                TempData["KhongDuyetLuong"] = "Lương không được duyệt!";
            }

            // Chuyển hướng về trang thông tin khách hàng
            return RedirectToAction(nameof(XemTatCaLichSu));
        }

        [HttpGet]
        public IActionResult ExportLichSuLuongExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("LichSuLuong");

                // Đặt tiêu đề cột
                string[] headers = new string[]
                {
            "STT", "Mã NV", "Họ tên", "Tổng thu nhập", "Ngày chi", "Tháng", "Năm",
            "Khen thưởng", "Phụ cấp", "Khoản trừ"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }

                // Lấy dữ liệu từ database
                var lichSuLuong = _context.Luongs
                    .Include(l => l.IdnhanVienNavigation)
                    .OrderByDescending(l => l.Nam)
                    .ThenByDescending(l => l.Thang)
                    .ToList();

                // Kiểm tra nếu không có dữ liệu lương nào
                if (lichSuLuong.Count == 0)
                {
                    TempData["ErrorMessage"] = "Không có dữ liệu lương!";
                    return RedirectToAction("XemTatCaLichSu"); // Hoặc trang phù hợp
                }
                // Điền dữ liệu
                int row = 2;
                int stt = 1;
                foreach (var l in lichSuLuong)
                {
                    var khenThuong = string.Join(", ", _context.LuongKhenthuongs
                        .Where(lk => lk.Idluong == l.Id)
                        .Select(lk => lk.IdkhenThuongNavigation.LyDo + " (" + lk.SoTien.ToString("N0") + ")"));

                    var phuCap = string.Join(", ", _context.LuongPhucaps
                        .Where(lp => lp.Idluong == l.Id)
                        .Select(lp => lp.IdtenPhuCapNavigation.LyDo + " (" + lp.SoTien.ToString("N0") + ")"));

                    var khoanTru = string.Join(", ", _context.LuongKhoantrus
                        .Where(lk => lk.Idluong == l.Id)
                        .Select(lk => lk.IdkhoanTruNavigation.LyDo + " (" + lk.SoTien.ToString("N0") + ")"));

                    worksheet.Cells[row, 1].Value = stt++;
                    worksheet.Cells[row, 2].Value = l.IdnhanVienNavigation.MaNv;
                    worksheet.Cells[row, 3].Value = l.IdnhanVienNavigation.HoTen;
                    worksheet.Cells[row, 4].Value = l.TongThuNhap;
                    worksheet.Cells[row, 5].Value = l.NgayChi?.ToString("dd/MM/yyyy HH:mm:ss");
                    worksheet.Cells[row, 6].Value = l.Thang;
                    worksheet.Cells[row, 7].Value = l.Nam;
                    worksheet.Cells[row, 8].Value = khenThuong;
                    worksheet.Cells[row, 9].Value = phuCap;
                    worksheet.Cells[row, 10].Value = khoanTru;

                    row++;
                }

                // Định dạng tiêu đề
                using (var range = worksheet.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                }

                // Tự động điều chỉnh độ rộng cột
                worksheet.Cells[1, 1, row - 1, headers.Length].AutoFitColumns();

                // Định dạng số tiền
                worksheet.Cells[2, 4, row - 1, 4].Style.Numberformat.Format = "#,##0";

                // Định dạng ngày tháng
                worksheet.Cells[2, 5, row - 1, 5].Style.Numberformat.Format = "dd/mm/yyyy HH:mm:ss";

                // Chuẩn bị file để tải về
                var stream = new MemoryStream(package.GetAsByteArray());
                string fileName = $"LichSuLuong_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
        [HttpGet]
        public IActionResult ExportLichSuLuongExcelTheoTrangThai(int trangThai)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("LichSuLuong");

                // Đặt tiêu đề cột
                string[] headers = new string[]
                {
            "STT", "Mã NV", "Họ tên", "Tổng thu nhập", "Ngày chi", "Tháng", "Năm",
            "Khen thưởng", "Phụ cấp", "Khoản trừ", "Trạng thái"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }

                // Lấy dữ liệu từ database theo trạng thái
                var lichSuLuong = _context.Luongs
                    .Include(l => l.IdnhanVienNavigation)
                    .Where(l => l.TrangThai == trangThai)
                    .OrderByDescending(l => l.Nam)
                    .ThenByDescending(l => l.Thang)
                    .ToList();

                // Kiểm tra nếu không có dữ liệu lương nào
                if (lichSuLuong.Count == 0)
                {
                    TempData["ErrorMessage"] = "Không có dữ liệu lương cho trạng thái này!";
                    return RedirectToAction("XemTatCaLichSu"); // Hoặc trang phù hợp
                }
                // Điền dữ liệu
                int row = 2;
                int stt = 1;
                foreach (var l in lichSuLuong)
                {
                    var khenThuong = string.Join(", ", _context.LuongKhenthuongs
                        .Where(lk => lk.Idluong == l.Id)
                        .Select(lk => lk.IdkhenThuongNavigation.LyDo + " (" + lk.SoTien.ToString("N0") + ")"));

                    var phuCap = string.Join(", ", _context.LuongPhucaps
                        .Where(lp => lp.Idluong == l.Id)
                        .Select(lp => lp.IdtenPhuCapNavigation.LyDo + " (" + lp.SoTien.ToString("N0") + ")"));

                    var khoanTru = string.Join(", ", _context.LuongKhoantrus
                        .Where(lk => lk.Idluong == l.Id)
                        .Select(lk => lk.IdkhoanTruNavigation.LyDo + " (" + lk.SoTien.ToString("N0") + ")"));

                    worksheet.Cells[row, 1].Value = stt++;
                    worksheet.Cells[row, 2].Value = l.IdnhanVienNavigation.MaNv;
                    worksheet.Cells[row, 3].Value = l.IdnhanVienNavigation.HoTen;
                    worksheet.Cells[row, 4].Value = l.TongThuNhap;
                    worksheet.Cells[row, 5].Value = l.NgayChi?.ToString("dd/MM/yyyy HH:mm:ss");
                    worksheet.Cells[row, 6].Value = l.Thang;
                    worksheet.Cells[row, 7].Value = l.Nam;
                    worksheet.Cells[row, 8].Value = khenThuong;
                    worksheet.Cells[row, 9].Value = phuCap;
                    worksheet.Cells[row, 10].Value = khoanTru;
                    worksheet.Cells[row, 11].Value = l.TrangThai == 1 ? "Chưa hoàn thành" : "Đã hoàn thành";

                    row++;
                }

                // Định dạng tiêu đề
                using (var range = worksheet.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                }

                // Tự động điều chỉnh độ rộng cột
                worksheet.Cells[1, 1, row - 1, headers.Length].AutoFitColumns();

                // Định dạng số tiền
                worksheet.Cells[2, 4, row - 1, 4].Style.Numberformat.Format = "#,##0";

                // Định dạng ngày tháng
                worksheet.Cells[2, 5, row - 1, 5].Style.Numberformat.Format = "dd/mm/yyyy HH:mm:ss";

                // Chuẩn bị file để tải về
                var stream = new MemoryStream(package.GetAsByteArray());
                string fileName = $"LichSuLuong_TrangThai_{trangThai}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
        [HttpGet]
        public IActionResult ExportLichSuLuongExcelTheoThangNam(int thang, int nam)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("LichSuLuong");

                // Tiêu đề cột
                string[] headers = new string[]
                {
            "STT", "Mã NV", "Họ tên", "Tổng thu nhập", "Ngày chi", "Tháng", "Năm",
            "Khen thưởng", "Phụ cấp", "Khoản trừ", "Trạng thái"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }

                // Lấy dữ liệu từ database theo tháng/năm
                var lichSuLuong = _context.Luongs
                    .Include(l => l.IdnhanVienNavigation)
                    .Where(l => l.Thang == thang && l.Nam == nam)
                    .OrderByDescending(l => l.NgayChi)
                    .ToList();

                // Kiểm tra nếu không có dữ liệu
                if (lichSuLuong.Count == 0)
                {
                    TempData["ErrorMessage"] = "Không có dữ liệu lương cho tháng/năm này!";
                    return RedirectToAction("XemTatCaLichSu");
                }

                // Điền dữ liệu vào Excel
                int row = 2;
                int stt = 1;
                foreach (var l in lichSuLuong)
                {
                    var khenThuong = string.Join(", ", _context.LuongKhenthuongs
                        .Where(lk => lk.Idluong == l.Id)
                        .Select(lk => lk.IdkhenThuongNavigation.LyDo + " (" + lk.SoTien.ToString("N0") + ")"));

                    var phuCap = string.Join(", ", _context.LuongPhucaps
                        .Where(lp => lp.Idluong == l.Id)
                        .Select(lp => lp.IdtenPhuCapNavigation.LyDo + " (" + lp.SoTien.ToString("N0") + ")"));

                    var khoanTru = string.Join(", ", _context.LuongKhoantrus
                        .Where(lk => lk.Idluong == l.Id)
                        .Select(lk => lk.IdkhoanTruNavigation.LyDo + " (" + lk.SoTien.ToString("N0") + ")"));

                    worksheet.Cells[row, 1].Value = stt++;
                    worksheet.Cells[row, 2].Value = l.IdnhanVienNavigation.MaNv;
                    worksheet.Cells[row, 3].Value = l.IdnhanVienNavigation.HoTen;
                    worksheet.Cells[row, 4].Value = l.TongThuNhap;
                    worksheet.Cells[row, 5].Value = l.NgayChi?.ToString("dd/MM/yyyy HH:mm:ss");
                    worksheet.Cells[row, 6].Value = l.Thang;
                    worksheet.Cells[row, 7].Value = l.Nam;
                    worksheet.Cells[row, 8].Value = khenThuong;
                    worksheet.Cells[row, 9].Value = phuCap;
                    worksheet.Cells[row, 10].Value = khoanTru;
                    worksheet.Cells[row, 11].Value = l.TrangThai == 1 ? "Chưa hoàn thành" : "Đã hoàn thành";

                    row++;
                }

                // Định dạng tiêu đề
                using (var range = worksheet.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                }

                // Tự động điều chỉnh độ rộng cột
                worksheet.Cells[1, 1, row - 1, headers.Length].AutoFitColumns();

                // Định dạng số tiền
                worksheet.Cells[2, 4, row - 1, 4].Style.Numberformat.Format = "#,##0";

                // Định dạng ngày tháng
                worksheet.Cells[2, 5, row - 1, 5].Style.Numberformat.Format = "dd/MM/yyyy HH:mm:ss";

                // Xuất file Excel
                var stream = new MemoryStream(package.GetAsByteArray());
                string fileName = $"LichSuLuong_{thang}_{nam}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
        [HttpGet]
        public IActionResult ExportLichSuLuongExcelTheoTrangThaiVaPhongBan(int? trangThai, int? idPhongBan)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("LichSuLuong");

                // Đặt tiêu đề cột
                string[] headers = new string[]
                {
            "STT", "Mã NV", "Họ tên", "Phòng ban", "Tổng thu nhập", "Ngày chi", "Tháng", "Năm",
            "Khen thưởng", "Phụ cấp", "Khoản trừ", "Trạng thái"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }

                // Lấy dữ liệu từ database
                var query = _context.Luongs
                    .Include(l => l.IdnhanVienNavigation)
                    .ThenInclude(l => l.IdphongBanNavigation)
                    .AsQueryable();

                // Áp dụng bộ lọc nếu có
                if (trangThai.HasValue)
                {
                    query = query.Where(l => l.TrangThai == trangThai.Value);
                }
                if (idPhongBan.HasValue)
                {
                    query = query.Where(l => l.IdnhanVienNavigation.IdphongBan == idPhongBan.Value);
                }

                var lichSuLuong = query
                    .OrderByDescending(l => l.Nam)
                    .ThenByDescending(l => l.Thang)
                    .ToList();

                // Kiểm tra nếu không có dữ liệu
                if (!lichSuLuong.Any())
                {
                    string message = "Không có dữ liệu lương";
                    if (trangThai.HasValue && idPhongBan.HasValue)
                    {
                        var tenPhongBan = _context.Phongbans
                            .Where(pb => pb.Id == idPhongBan.Value)
                            .Select(pb => pb.TenPb)
                            .FirstOrDefault() ?? idPhongBan.Value.ToString();
                        message += $" cho trạng thái '{(trangThai.Value == 1 ? "Chưa hoàn thành" : "Đã hoàn thành")}' và phòng ban '{tenPhongBan}'";
                    }
                    else if (trangThai.HasValue)
                    {
                        message += $" cho trạng thái '{(trangThai.Value == 1 ? "Chưa hoàn thành" : "Đã hoàn thành")}'";
                    }
                    else if (idPhongBan.HasValue)
                    {
                        var tenPhongBan = _context.Phongbans
                            .Where(pb => pb.Id == idPhongBan.Value)
                            .Select(pb => pb.TenPb)
                            .FirstOrDefault() ?? idPhongBan.Value.ToString();
                        message += $" cho phòng ban '{tenPhongBan}'";
                    }
                    else
                    {
                        message += " nào!";
                    }

                    TempData["ErrorMessage"] = message;
                    return RedirectToAction("XemTatCaLichSu"); // Hoặc trang phù hợp
                }

                // Điền dữ liệu
                int row = 2;
                int stt = 1;
                foreach (var l in lichSuLuong)
                {
                    var khenThuong = string.Join(", ", _context.LuongKhenthuongs
                        .Where(lk => lk.Idluong == l.Id)
                        .Select(lk => lk.IdkhenThuongNavigation.LyDo + " (" + lk.SoTien.ToString("N0") + ")"));

                    var phuCap = string.Join(", ", _context.LuongPhucaps
                        .Where(lp => lp.Idluong == l.Id)
                        .Select(lp => lp.IdtenPhuCapNavigation.LyDo + " (" + lp.SoTien.ToString("N0") + ")"));

                    var khoanTru = string.Join(", ", _context.LuongKhoantrus
                        .Where(lk => lk.Idluong == l.Id)
                        .Select(lk => lk.IdkhoanTruNavigation.LyDo + " (" + lk.SoTien.ToString("N0") + ")"));

                    worksheet.Cells[row, 1].Value = stt++;
                    worksheet.Cells[row, 2].Value = l.IdnhanVienNavigation.MaNv;
                    worksheet.Cells[row, 3].Value = l.IdnhanVienNavigation.HoTen;
                    worksheet.Cells[row, 4].Value = l.IdnhanVienNavigation.IdphongBanNavigation?.TenPb ?? "Chưa xác định";
                    worksheet.Cells[row, 5].Value = l.TongThuNhap;
                    worksheet.Cells[row, 6].Value = l.NgayChi?.ToString("dd/MM/yyyy HH:mm:ss");
                    worksheet.Cells[row, 7].Value = l.Thang;
                    worksheet.Cells[row, 8].Value = l.Nam;
                    worksheet.Cells[row, 9].Value = khenThuong;
                    worksheet.Cells[row, 10].Value = phuCap;
                    worksheet.Cells[row, 11].Value = khoanTru;
                    worksheet.Cells[row, 12].Value = l.TrangThai == 1 ? "Chưa hoàn thành" : "Đã hoàn thành";

                    row++;
                }

                // Định dạng tiêu đề
                using (var range = worksheet.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                // Tự động điều chỉnh độ rộng cột
                worksheet.Cells[1, 1, row - 1, headers.Length].AutoFitColumns();

                // Định dạng số tiền
                worksheet.Cells[2, 5, row - 1, 5].Style.Numberformat.Format = "#,##0";

                // Định dạng ngày tháng
                worksheet.Cells[2, 6, row - 1, 6].Style.Numberformat.Format = "dd/mm/yyyy HH:mm:ss";

                // Tạo tên file dựa trên tiêu chí lọc
                string fileName = "LichSuLuong";
                if (trangThai.HasValue && idPhongBan.HasValue)
                {
                    var tenPhongBan = _context.Phongbans
                        .Where(pb => pb.Id == idPhongBan.Value)
                        .Select(pb => pb.TenPb)
                        .FirstOrDefault() ?? idPhongBan.Value.ToString();
                    var tenTrangThai = trangThai.Value == 1 ? "ChuaHoanThanh" : "DaHoanThanh"; // Hardcode tên trạng thái
                    fileName = $"LichSuLuong_TrangThai_{tenTrangThai}_PhongBan_{tenPhongBan}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                }
                else if (trangThai.HasValue)
                {
                    var tenTrangThai = trangThai.Value == 1 ? "ChuaHoanThanh" : "DaHoanThanh"; // Hardcode tên trạng thái
                    fileName = $"LichSuLuong_TrangThai_{tenTrangThai}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                }
                else if (idPhongBan.HasValue)
                {
                    var tenPhongBan = _context.Phongbans
                        .Where(pb => pb.Id == idPhongBan.Value)
                        .Select(pb => pb.TenPb)
                        .FirstOrDefault() ?? idPhongBan.Value.ToString();
                    fileName = $"LichSuLuong_PhongBan_{tenPhongBan}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                }
                else
                {
                    fileName = $"LichSuLuong_TatCa_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                }

                var stream = new MemoryStream(package.GetAsByteArray());
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
    }
}

